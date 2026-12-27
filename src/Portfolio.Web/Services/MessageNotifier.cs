using System.Threading.Channels;
using Microsoft.EntityFrameworkCore;
using Portfolio.Core.Entities;
using Portfolio.Data;

namespace Portfolio.Web.Services;

public partial class MessageNotifier(
    IServiceScopeFactory scopes,
    IMailSender mail,
    TimeProvider clock,
    ILogger<MessageNotifier> logger) : BackgroundService
{
    private static readonly TimeSpan RetryAfter = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan GiveUpAfter = TimeSpan.FromDays(7);

    private readonly Channel<bool> _wake = Channel.CreateBounded<bool>(
        new BoundedChannelOptions(1) { FullMode = BoundedChannelFullMode.DropWrite });

    public void Wake() => _wake.Writer.TryWrite(true);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!mail.IsConfigured)
        {
            LogNotConfigured();
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            await SendPendingAsync(stoppingToken);

            using var wait = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
            wait.CancelAfter(RetryAfter);
            try
            {
                await _wake.Reader.ReadAsync(wait.Token);
            }
            catch (OperationCanceledException)
            {
            }
        }
    }

    public async Task<int> SendPendingAsync(CancellationToken cancellation)
    {
        var sent = 0;
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<PortfolioDbContext>();
            var oldest = clock.GetUtcNow().UtcDateTime - GiveUpAfter;
            var pending = await db.Messages
                .Where(m => m.NotifiedUtc == null && m.ReceivedUtc > oldest)
                .OrderBy(m => m.Id)
                .ToListAsync(cancellation);

            foreach (var message in pending)
            {
                if (!await TrySendAsync(message, cancellation))
                {
                    continue;
                }

                message.NotifiedUtc = clock.GetUtcNow().UtcDateTime;
                await db.SaveChangesAsync(cancellation);
                sent++;
            }
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            LogCheckFailed(error);
        }

        return sent;
    }

    private async Task<bool> TrySendAsync(ContactMessage message, CancellationToken cancellation)
    {
        try
        {
            await mail.SendAsync(message, cancellation);
            return true;
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            LogSendFailed(error, message.Id);
            return false;
        }
    }

    [LoggerMessage(LogLevel.Information, "Email is not configured. Contact messages are kept in the admin inbox only.")]
    private partial void LogNotConfigured();

    [LoggerMessage(LogLevel.Error, "Could not email contact message {MessageId}. It is safe in the inbox, and I will try again.")]
    private partial void LogSendFailed(Exception error, int messageId);

    [LoggerMessage(LogLevel.Error, "Could not check for contact messages to email. I will try again.")]
    private partial void LogCheckFailed(Exception error);
}
