using Portfolio.Web.Services;

namespace Portfolio.Web.Models;

public class ShellViewModel
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public string? CanonicalUrl { get; init; }
    public string? ImageUrl { get; init; }
    public string? PreloadImageUrl { get; init; }
    public bool HideFromSearch { get; init; }
    public ClientAssets? Assets { get; set; }

    public string? InitialDataJson { get; init; }
    public SiteDto? Site { get; init; }
    public ProjectDto? Project { get; init; }
}
