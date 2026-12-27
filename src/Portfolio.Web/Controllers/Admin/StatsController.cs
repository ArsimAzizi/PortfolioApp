using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolio.Core.Entities;
using Portfolio.Data;
using Portfolio.Web.Models;
using Portfolio.Web.Services;

namespace Portfolio.Web.Controllers.Admin;

public class StatsController(PortfolioDbContext db, IMailSender mail, TimeProvider clock) : AdminController
{
    [HttpGet]
    public async Task<StatsDto> Get(CancellationToken cancellation, int days = 30)
    {
        days = Math.Clamp(days, 7, 90);
        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var from = today.AddDays(1 - days);

        var rows = await db.DailyViews.AsNoTracking().Where(v => v.Day >= from && v.Day <= today).ToListAsync(cancellation);
        var names = await db.Projects.Select(p => new { p.Slug, p.Name })
            .ToDictionaryAsync(p => $"/projects/{p.Slug}", p => p.Name, cancellation);

        var downloads = rows.Where(r => r.Path == DailyView.CvPath).Sum(r => r.Count);
        var pages = rows.Where(r => r.Path != DailyView.CvPath).ToList();
        var unread = await db.Messages.CountAsync(m => m.ReadUtc == null && !m.IsArchived, cancellation);

        return new StatsDto(
            days, pages.Sum(r => r.Count), downloads, unread, mail.IsConfigured, CountByDay(pages, from, days), CountByPage(pages, names));
    }

    private static DayCountDto[] CountByDay(List<DailyView> pages, DateOnly from, int days)
    {
        var counts = pages.GroupBy(r => r.Day).ToDictionary(g => g.Key, g => g.Sum(r => r.Count));
        return [.. Enumerable.Range(0, days).Select(from.AddDays).Select(day => new DayCountDto(day, counts.GetValueOrDefault(day)))];
    }

    private static PageCountDto[] CountByPage(List<DailyView> pages, Dictionary<string, string> names) =>
        [.. pages.GroupBy(r => r.Path)
            .Select(g => new PageCountDto(g.Key, TitleOf(g.Key, names), g.Sum(r => r.Count)))
            .OrderByDescending(p => p.Count)];

    private static string TitleOf(string path, Dictionary<string, string> names) =>
        path == "/" ? "Home page" : names.GetValueOrDefault(path, path);
}
