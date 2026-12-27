using Microsoft.AspNetCore.Mvc;
using Portfolio.Core.Entities;
using Portfolio.Core.Rules;
using Portfolio.Data;
using Portfolio.Web.Models;
using Portfolio.Web.Services;

namespace Portfolio.Web.Controllers.Admin;

[Route("api/admin/projects/{id:int}/images")]
public class ProjectImagesController(PortfolioDbContext db, FileStore files) : AdminController
{
    private const int MaxImages = 12;

    [HttpPost]
    [RequestSizeLimit(FileStore.MaxImageBytes + 64 * 1024)]
    public async Task<ActionResult<ImageDto[]>> Add(
        int id, IFormFile file, [FromForm] ImageInput input, CancellationToken cancellation)
    {
        if (await db.FindProjectAsync(id, cancellation) is not { } project)
        {
            return NotFound();
        }

        if (project.Images.Count >= MaxImages)
        {
            return Invalid("file", $"A project can have {MaxImages} pictures. Delete one first.");
        }

        if (file.Length > FileStore.MaxImageBytes)
        {
            return Invalid("file", "The picture is larger than 5 MB.");
        }

        if (await files.SaveImageAsync(file, cancellation) is not var (name, info))
        {
            return Invalid("file", "This file is not a JPEG, PNG or WebP picture.");
        }

        project.Images.Add(new ProjectImage
        {
            FileName = name,
            AltText = input.AltText.Trim(),
            Width = info.Width,
            Height = info.Height,
            SortOrder = project.Images.Count == 0 ? 0 : project.Images.Max(i => i.SortOrder) + 1
        });
        await db.SaveChangesAsync(cancellation);
        return ImageDto.FromAll(project.Images);
    }

    [HttpPut("order")]
    public async Task<ActionResult<ImageDto[]>> Reorder(int id, OrderInput input, CancellationToken cancellation)
    {
        if (await db.FindProjectAsync(id, cancellation) is not { } project)
        {
            return NotFound();
        }

        var images = project.Images.ToDictionary(i => i.Id);
        if (!Ordering.TryApply(images, input.Ids, (image, position) => image.SortOrder = position))
        {
            return ChangedElsewhere();
        }

        await db.SaveChangesAsync(cancellation);
        return ImageDto.FromAll(project.Images);
    }

    [HttpPut("{imageId:int}")]
    public async Task<ActionResult<ImageDto[]>> Describe(int id, int imageId, ImageInput input, CancellationToken cancellation)
    {
        var project = await db.FindProjectAsync(id, cancellation);
        if (project?.Images.SingleOrDefault(i => i.Id == imageId) is not { } image)
        {
            return NotFound();
        }

        image.AltText = input.AltText.Trim();
        await db.SaveChangesAsync(cancellation);
        return ImageDto.FromAll(project.Images);
    }

    [HttpDelete("{imageId:int}")]
    public async Task<ActionResult<ImageDto[]>> Delete(int id, int imageId, CancellationToken cancellation)
    {
        var project = await db.FindProjectAsync(id, cancellation);
        if (project?.Images.SingleOrDefault(i => i.Id == imageId) is not { } image)
        {
            return NotFound();
        }

        project.Images.Remove(image);
        await db.SaveChangesAsync(cancellation);
        files.DeleteImage(image.FileName);
        return ImageDto.FromAll(project.Images);
    }
}
