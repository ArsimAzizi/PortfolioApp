using Microsoft.EntityFrameworkCore;
using Portfolio.Core.Entities;
using Portfolio.Data;

namespace Portfolio.Web.Services;

public class ViewCounter(PortfolioDbContext db, TimeProvider clock)
{
    private static readonly string[] BotWords = ["bot", "crawl", "spider", "preview", "slurp", "headless", "monitor", "curl", "python"];

    public static bool IsVisitor(HttpContext http) => !http.User.IsOwner() && !IsBot(http.Request.Headers.UserAgent);

    private static bool IsBot(string? userAgent) =>
        string.IsNullOrWhiteSpace(userAgent)
        || BotWords.Any(word => userAgent.Contains(word, StringComparison.OrdinalIgnoreCase));

    public async Task<bool> CountAsync(string? path, CancellationToken cancellation)
    {
        if (!await IsPublicPageAsync(path, cancellation))
        {
            return false;
        }

        var day = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);

        await db.Database.ExecuteSqlAsync(
            $"""
             INSERT INTO "DailyViews" ("Day", "Path", "Count") VALUES ({day}, {path}, 1)
             ON CONFLICT ("Day", "Path") DO UPDATE SET "Count" = "Count" + 1
             """, cancellation);
        return true;
    }

    private async Task<bool> IsPublicPageAsync(string? path, CancellationToken cancellation)
    {
        const string projects = "/projects/";
        return path switch
        {
            "/" or DailyView.CvPath => true,
            not null when path.StartsWith(projects, StringComparison.Ordinal) =>
                await db.Projects.AnyAsync(p => p.IsPublished && p.Slug == path.Substring(projects.Length), cancellation),
            _ => false
        };
    }
}
