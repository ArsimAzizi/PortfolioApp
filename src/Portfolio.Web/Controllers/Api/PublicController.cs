using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Portfolio.Core.Entities;
using Portfolio.Data;
using Portfolio.Web.Models;
using Portfolio.Web.Services;

namespace Portfolio.Web.Controllers.Api;

[ApiController]
[Route("api")]
public partial class PublicController(PublicContent content, TimeProvider clock, ILogger<PublicController> logger) : ControllerBase
{
    [HttpGet("site")]
    public Task<SiteDto> Site(CancellationToken cancellation) => content.GetSiteAsync(cancellation);

    [HttpGet("projects/{slug}")]
    public async Task<ActionResult<ProjectDto>> Project(string slug, CancellationToken cancellation)
    {
        var project = await content.GetProjectAsync(slug, includeDrafts: User.IsOwner(), cancellation);
        return project is null ? NotFound() : project;
    }

    [HttpPost("messages")]
    [EnableRateLimiting(RateLimits.Messages)]
    public async Task<IActionResult> SendMessage(
        MessageInput input, [FromServices] PortfolioDbContext db, [FromServices] MessageNotifier notifier,
        CancellationToken cancellation)
    {
        if (!string.IsNullOrEmpty(input.Website))
        {
            LogDroppedMessage();
            return Accepted();
        }

        db.Messages.Add(new ContactMessage
        {
            Name = input.Name.Trim(),
            Email = input.Email.Trim(),
            Body = input.Body.Trim(),
            ReceivedUtc = clock.GetUtcNow().UtcDateTime
        });
        await db.SaveChangesAsync(cancellation);
        notifier.Wake();
        return Accepted();
    }

    [HttpPost("views")]
    [IgnoreAntiforgeryToken]
    [EnableRateLimiting(RateLimits.Views)]
    public async Task<IActionResult> CountView(ViewInput input, [FromServices] ViewCounter views, CancellationToken cancellation)
    {
        if (ViewCounter.IsVisitor(HttpContext) && input.Path != DailyView.CvPath)
        {
            await views.CountAsync(input.Path, cancellation);
        }

        return NoContent();
    }

    [LoggerMessage(LogLevel.Information, "Dropped a contact message, because the hidden field was filled in.")]
    private partial void LogDroppedMessage();
}
