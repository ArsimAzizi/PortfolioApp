using System.Net;
using System.Net.Sockets;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Portfolio.Web.Services;

public static class RateLimits
{
    public const string Login = "login";
    public const string Messages = "messages";
    public const string Views = "views";

    public static IServiceCollection AddRateLimits(this IServiceCollection services) => services.AddRateLimiter(limiter =>
    {
        limiter.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        limiter.OnRejected = async (context, cancellation) =>
            await context.HttpContext.Response.WriteAsJsonAsync(
                new ProblemDetails { Status = 429, Title = "Too many tries. Wait a little and try again." },
                options: null, contentType: "application/problem+json", cancellation);

        limiter.AddPolicy(Login, http => PerVisitor(http, l => l.LoginsPerMinute, TimeSpan.FromMinutes(1)));
        limiter.AddPolicy(Messages, http => PerVisitor(http, l => l.MessagesPerHour, TimeSpan.FromHours(1)));
        limiter.AddPolicy(Views, http => PerVisitor(http, l => l.ViewsPerMinute, TimeSpan.FromMinutes(1)));
    });

    private static RateLimitPartition<string> PerVisitor(HttpContext http, Func<LimitOptions, int> count, TimeSpan window)
    {
        var limits = http.RequestServices.GetRequiredService<IOptions<LimitOptions>>().Value;
        return RateLimitPartition.GetFixedWindowLimiter(
            VisitorKey(http.Connection.RemoteIpAddress),
            _ => new FixedWindowRateLimiterOptions { PermitLimit = count(limits), Window = window });
    }

    public static string VisitorKey(IPAddress? address)
    {
        if (address is null)
        {
            return "unknown";
        }

        if (address.IsIPv4MappedToIPv6)
        {
            address = address.MapToIPv4();
        }

        return address.AddressFamily == AddressFamily.InterNetworkV6
            ? Convert.ToHexString(address.GetAddressBytes().AsSpan(0, 8))
            : address.ToString();
    }
}
