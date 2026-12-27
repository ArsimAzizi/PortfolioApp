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

        var pages = rows.Where(r => r.Path != DailyView.CvPath).ToList();
        var perDay = pages.GroupBy(r => r.Day).ToDictionary(g => g.Key, g => g.Sum(r => r.Count));

        return new StatsDto(
            days,
            pages.Sum(r => r.Count),
            rows.Where(r => r.Path == DailyView.CvPath).Sum(r => r.Count),
            await db.Messages.CountAsync(m => m.ReadUtc == null && !m.IsArchived, cancellation),
            mail.IsConfigured,
            [.. Enumerable.Range(0, days).Select(i => from.AddDays(i)).Select(d => new DayCountDto(d, perDay.GetValueOrDefault(d)))],
            [.. pages.GroupBy(r => r.Path)
                .Select(g => new PageCountDto(g.Key, g.Key == "/" ? "Home page" : names.GetValueOrDefault(g.Key, g.Key), g.Sum(r => r.Count)))
                .OrderByDescending(p => p.Count)]);
    }
}
