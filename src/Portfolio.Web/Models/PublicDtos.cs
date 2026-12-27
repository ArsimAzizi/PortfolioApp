using Portfolio.Core.Entities;

namespace Portfolio.Web.Models;

public record SiteDto(
    string FullName, string Headline, string Intro, string Availability,
    string ContactHeading, string ContactText, string? PublicEmail, string? LinkedInUrl, string? GitHubUrl,
    bool HasCv,
    IReadOnlyList<Principle> Principles,
    IReadOnlyList<SkillGroup> Skills,
    IReadOnlyList<EducationItem> Education,
    IReadOnlyList<LanguageItem> Languages,
    IReadOnlyList<LogEntry> WorkLog,
    IReadOnlyList<ProjectSummaryDto> Projects);

public record ImageDto(int Id, string Url, string AltText, int Width, int Height)
{
    public static ImageDto From(ProjectImage image) =>
        new(image.Id, $"/media/{image.FileName}", image.AltText, image.Width, image.Height);

    public static ImageDto[] FromAll(IEnumerable<ProjectImage> images) =>
        [.. images.OrderBy(i => i.SortOrder).ThenBy(i => i.Id).Select(From)];
}

public record ProjectSummaryDto(
    string Slug, string Name, string Tagline, string Summary, string Period, string Size, string Accent,
    IReadOnlyList<string> Technologies, IReadOnlyList<ImageDto> Images)
{
    public static ProjectSummaryDto From(Project p) =>
        new(p.Slug, p.Name, p.Tagline, p.Summary, p.Period, p.Size, p.Accent, p.Technologies, ImageDto.FromAll(p.Images));
}

public record ProjectDto(
    string Slug, string Name, string Tagline, string Summary, string Period, string Size, string Accent,
    string? RepoUrl, string? LiveUrl, string? CodeNote, bool IsPublished,
    IReadOnlyList<string> Technologies, IReadOnlyList<Highlight> Highlights, IReadOnlyList<Layer> Layers,
    IReadOnlyList<ImageDto> Images)
{
    public static ProjectDto From(Project p) =>
        new(p.Slug, p.Name, p.Tagline, p.Summary, p.Period, p.Size, p.Accent, p.RepoUrl, p.LiveUrl, p.CodeNote,
            p.IsPublished, p.Technologies, p.Highlights, p.Layers, ImageDto.FromAll(p.Images));
}

public record SessionDto(bool SignedIn, string? Email, bool NeedsSetup, string CsrfToken);
