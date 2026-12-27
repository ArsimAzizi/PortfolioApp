using Portfolio.Core.Entities;

namespace Portfolio.Web.Models;

public record ProjectRowDto(int Id, string Slug, string Name, string Tagline, bool IsPublished, DateTime UpdatedUtc, string? CoverUrl);

public record ProjectEditDto(
    int Id, Guid Version, string Name, string Slug, string Tagline, string Summary, string Period, string Size,
    string? RepoUrl, string? LiveUrl, string? CodeNote, string Accent, bool IsPublished, DateTime UpdatedUtc,
    IReadOnlyList<string> Technologies, IReadOnlyList<Highlight> Highlights, IReadOnlyList<Layer> Layers,
    IReadOnlyList<ImageDto> Images)
{
    public static ProjectEditDto From(Project p) =>
        new(p.Id, p.Version, p.Name, p.Slug, p.Tagline, p.Summary, p.Period, p.Size, p.RepoUrl, p.LiveUrl, p.CodeNote,
            p.Accent, p.IsPublished, p.UpdatedUtc, p.Technologies, p.Highlights, p.Layers, ImageDto.FromAll(p.Images));
}

public record TitledTextDto(string Title, string Text);

public record ProfileEditDto(
    Guid Version, string FullName, string Headline, string Intro, string Availability,
    string ContactHeading, string ContactText, string? PublicEmail, string? LinkedInUrl, string? GitHubUrl, bool HasCv,
    IReadOnlyList<TitledTextDto> Principles, IReadOnlyList<SkillGroup> Skills,
    IReadOnlyList<TitledTextDto> Education, IReadOnlyList<LanguageItem> Languages, IReadOnlyList<LogEntry> WorkLog)
{
    public static ProfileEditDto From(SiteProfile p) =>
        new(p.Version, p.FullName, p.Headline, p.Intro, p.Availability, p.ContactHeading, p.ContactText,
            p.PublicEmail, p.LinkedInUrl, p.GitHubUrl, p.CvFileName is not null,
            [.. p.Principles.Select(x => new TitledTextDto(x.Title, x.Text))], p.Skills,
            [.. p.Education.Select(x => new TitledTextDto(x.Title, x.Details))], p.Languages,
            [.. p.WorkLog.OrderByDescending(e => e.Date)]);
}

public record MessageDto(int Id, string Name, string Email, string Body, DateTime ReceivedUtc, bool IsRead, bool IsArchived);

public record DayCountDto(DateOnly Day, int Count);

public record PageCountDto(string Path, string Title, int Count);

public record StatsDto(
    int Days, int TotalViews, int CvDownloads, int UnreadMessages, bool EmailConfigured,
    IReadOnlyList<DayCountDto> ByDay, IReadOnlyList<PageCountDto> ByPage);
