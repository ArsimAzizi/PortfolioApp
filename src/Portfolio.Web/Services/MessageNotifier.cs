using System.Threading.Channels;
using Microsoft.EntityFrameworkCore;
using Portfolio.Data;

namespace Portfolio.Web.Services;

public class MessageNotifier(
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

    protected override async Task ExecuteAsync(CancellationToken stopping)
    {
        if (!mail.IsConfigured)
        {
            logger.LogInformation("Email is not configured. Contact messages are kept in the admin inbox only.");
            return;
        }

        while (!stopping.IsCancellationRequested)
        {
            await SendPendingAsync(stopping);

            using var wait = CancellationTokenSource.CreateLinkedTokenSource(stopping);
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
                await mail.SendAsync(message, cancellation);
                message.NotifiedUtc = clock.GetUtcNow().UtcDateTime;
                await db.SaveChangesAsync(cancellation);
                sent++;
            }
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            logger.LogError(error, "Could not email a contact message. It is safe in the inbox, and I will try again.");
        }

        return sent;
    }
}
