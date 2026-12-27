using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Portfolio.Core.Entities;
using Portfolio.Data;
using Portfolio.Web.Models;

namespace Portfolio.Web.Services;

public class PublicContent(PortfolioDbContext db)
{
    public async Task<SiteDto> GetSiteAsync(CancellationToken cancellation)
    {
        var profile = await db.Profiles.AsNoTracking().SingleAsync(cancellation);
        var projects = await db.Projects.AsNoTracking()
            .Include(p => p.Images)
            .Where(p => p.IsPublished)
            .OrderBy(p => p.SortOrder).ThenBy(p => p.Id)
            .ToListAsync(cancellation);

        return new SiteDto(
            profile.FullName, profile.Headline, profile.Intro, profile.Availability,
            profile.ContactHeading, profile.ContactText, profile.PublicEmail, profile.LinkedInUrl, profile.GitHubUrl,
            profile.CvFileName is not null,
            profile.Principles, profile.Skills, profile.Education, profile.Languages,
            [.. profile.WorkLog.OrderByDescending(e => e.Date)],
            [.. projects.Select(ProjectSummaryDto.From)]);
    }

    public async Task<ProjectDto?> GetProjectAsync(string slug, bool includeDrafts, CancellationToken cancellation)
    {
        Expression<Func<Project, bool>> visible = includeDrafts ? _ => true : p => p.IsPublished;
        var project = await db.Projects.AsNoTracking()
            .Include(p => p.Images)
            .Where(visible)
            .SingleOrDefaultAsync(p => p.Slug == slug, cancellation);
        return project is null ? null : ProjectDto.From(project);
    }
}
