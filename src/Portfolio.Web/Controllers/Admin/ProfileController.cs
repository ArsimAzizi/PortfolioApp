using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Web.Models;
using Portfolio.Web.Services;

namespace Portfolio.Web.Controllers.Admin;

public class ProfileController(PortfolioDbContext db, FileStore files) : AdminController
{
    [HttpGet]
    public async Task<ProfileEditDto> Get(CancellationToken cancellation) =>
        ProfileEditDto.From(await db.Profiles.AsNoTracking().SingleAsync(cancellation));

    [HttpPut]
    public async Task<ActionResult<ProfileEditDto>> Update(ProfileInput input, CancellationToken cancellation)
    {
        var profile = await db.Profiles.SingleAsync(cancellation);
        db.Entry(profile).Property(p => p.Version).OriginalValue = input.Version;
        input.ApplyTo(profile);
        profile.Version = Guid.NewGuid();
        try
        {
            await db.SaveChangesAsync(cancellation);
        }
        catch (DbUpdateConcurrencyException)
        {
            return ChangedElsewhere();
        }

        return ProfileEditDto.From(profile);
    }

    [HttpPut("cv")]
    [RequestSizeLimit(FileStore.MaxCvBytes + 64 * 1024)]
    public async Task<IActionResult> ReplaceCv(IFormFile file, CancellationToken cancellation)
    {
        if (file.Length > FileStore.MaxCvBytes)
        {
            return Invalid("file", "The PDF is larger than 10 MB.");
        }

        if (await files.SaveCvAsync(file, cancellation) is not { } name)
        {
            return Invalid("file", "This file is not a PDF.");
        }

        await SetCvAsync(name, cancellation);
        return NoContent();
    }

    [HttpDelete("cv")]
    public async Task<IActionResult> DeleteCv(CancellationToken cancellation)
    {
        await SetCvAsync(null, cancellation);
        return NoContent();
    }

    private async Task SetCvAsync(string? name, CancellationToken cancellation)
    {
        var profile = await db.Profiles.SingleAsync(cancellation);
        var old = profile.CvFileName;
        profile.CvFileName = name;
        await db.SaveChangesAsync(cancellation);
        if (old is not null)
        {
            files.DeleteCv(old);
        }
    }
}
