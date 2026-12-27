using System.Net.Mime;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolio.Core.Entities;
using Portfolio.Data;
using Portfolio.Web.Models;
using Portfolio.Web.Services;

namespace Portfolio.Web.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
public class SiteController(PublicContent content, ViteManifest manifest) : Controller
{
    private static readonly JsonSerializerOptions ScriptJson = new(JsonSerializerDefaults.Web);

    [HttpGet("/")]
    public async Task<IActionResult> Home(CancellationToken cancellation)
    {
        var site = await content.GetSiteAsync(cancellation);
        var images = site.Projects.SelectMany(p => p.Images).ToList();
        return Shell(new ShellViewModel
        {
            Title = $"{site.FullName}, .NET developer",
            Description = site.Intro,
            CanonicalUrl = Absolute("/"),
            ImageUrl = Absolute(First(images)?.Url),
            PreloadImageUrl = FirstWide(images)?.Url,
            Site = site,
            InitialDataJson = ToJson(new { site })
        });
    }

    [HttpGet("/projects/{slug}")]
    public async Task<IActionResult> Project(string slug, CancellationToken cancellation)
    {
        var project = await content.GetProjectAsync(slug, includeDrafts: User.IsOwner(), cancellation);
        if (project is null)
        {
            return await Missing(cancellation);
        }

        var site = await content.GetSiteAsync(cancellation);
        return Shell(new ShellViewModel
        {
            Title = $"{project.Name}, a project by {site.FullName}",
            Description = $"{project.Tagline}. {project.Summary}",
            CanonicalUrl = Absolute($"/projects/{project.Slug}"),
            ImageUrl = Absolute(First(project.Images)?.Url),
            PreloadImageUrl = (FirstWide(project.Images) ?? First(project.Images))?.Url,
            HideFromSearch = !project.IsPublished,
            Site = site,
            Project = project,
            InitialDataJson = ToJson(new { site, project })
        });
    }

    [HttpGet("/admin/{**path}")]
    public IActionResult Admin() => Shell(new ShellViewModel
    {
        Title = "Admin",
        Description = "",
        HideFromSearch = true
    });

    public async Task<IActionResult> Missing(CancellationToken cancellation)
    {
        var site = await content.GetSiteAsync(cancellation);
        Response.StatusCode = StatusCodes.Status404NotFound;
        return Shell(new ShellViewModel
        {
            Title = $"Page not found, {site.FullName}",
            Description = "",
            HideFromSearch = true,
            InitialDataJson = ToJson(new { site })
        });
    }

    [HttpGet("/cv")]
    public async Task<IActionResult> Cv(
        [FromServices] PortfolioDbContext db, [FromServices] FileStore files, [FromServices] ViewCounter views,
        CancellationToken cancellation)
    {
        var profile = await db.Profiles.AsNoTracking().SingleAsync(cancellation);
        if (profile.CvFileName is null || !System.IO.File.Exists(files.CvPath(profile.CvFileName)))
        {
            return await Missing(cancellation);
        }

        if (ViewCounter.IsVisitor(HttpContext))
        {
            await views.CountAsync(DailyView.CvPath, cancellation);
        }

        Response.Headers.CacheControl = "no-cache";
        return PhysicalFile(files.CvPath(profile.CvFileName), MediaTypeNames.Application.Pdf,
            $"{profile.FullName.Replace(' ', '-')}-Portfolio.pdf");
    }

    [HttpGet("/sitemap.xml")]
    public async Task<IActionResult> Sitemap(CancellationToken cancellation)
    {
        XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
        var site = await content.GetSiteAsync(cancellation);
        var addresses = site.Projects.Select(p => $"/projects/{p.Slug}").Prepend("/");
        var xml = new XDocument(new XElement(ns + "urlset",
            addresses.Select(a => new XElement(ns + "url", new XElement(ns + "loc", Absolute(a))))));
        return Content($"<?xml version=\"1.0\" encoding=\"utf-8\"?>\n{xml}", MediaTypeNames.Application.Xml, Encoding.UTF8);
    }

    [HttpGet("/robots.txt")]
    public IActionResult Robots() =>
        Content($"User-agent: *\nDisallow: /admin\nDisallow: /api\nSitemap: {Absolute("/sitemap.xml")}\n", MediaTypeNames.Text.Plain);

    private ViewResult Shell(ShellViewModel model)
    {
        Response.Headers.CacheControl = "no-cache";
        model.Assets = manifest.Current;
        return View("Shell", model);
    }

    private static string ToJson(object data) => JsonSerializer.Serialize(data, ScriptJson);

    private static ImageDto? First(IReadOnlyList<ImageDto> images) => images.Count > 0 ? images[0] : null;

    private static ImageDto? FirstWide(IEnumerable<ImageDto> images) => images.FirstOrDefault(i => i.Width >= i.Height);

    private string? Absolute(string? path) => path is null ? null : $"{Request.Scheme}://{Request.Host}{path}";
}
