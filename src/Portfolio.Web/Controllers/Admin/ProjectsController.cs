using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Portfolio.Core.Entities;
using Portfolio.Data;
using Portfolio.Web.Models;
using Portfolio.Web.Services;

namespace Portfolio.Web.Controllers.Admin;

public class ProjectsController(PortfolioDbContext db, FileStore files, TimeProvider clock) : AdminController
{
    private const int MaxImages = 12;
    private const int SqliteUniqueViolation = 2067;

    [HttpGet]
    public async Task<ProjectRowDto[]> List(CancellationToken cancellation)
    {
        var projects = await db.Projects.AsNoTracking().Include(p => p.Images)
            .OrderBy(p => p.SortOrder).ThenBy(p => p.Id).ToListAsync(cancellation);
        return [.. projects.Select(p => new ProjectRowDto(
            p.Id, p.Slug, p.Name, p.Tagline, p.IsPublished, p.UpdatedUtc, ImageDto.FromAll(p.Images).FirstOrDefault()?.Url))];
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProjectEditDto>> Get(int id, CancellationToken cancellation) =>
        await FindAsync(id, cancellation) is { } project ? ProjectEditDto.From(project) : NotFound();

    [HttpPost]
    public async Task<ActionResult<ProjectEditDto>> Create(ProjectInput input, CancellationToken cancellation)
    {
        var project = new Project
        {
            SortOrder = await db.Projects.AnyAsync(cancellation)
                ? await db.Projects.MaxAsync(p => p.SortOrder, cancellation) + 1
                : 0
        };
        db.Projects.Add(project);
        return await SaveAsync(project, input, cancellation) is { } problem
            ? problem
            : CreatedAtAction(nameof(Get), new { id = project.Id }, ProjectEditDto.From(project));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProjectEditDto>> Update(int id, ProjectInput input, CancellationToken cancellation)
    {
        if (await FindAsync(id, cancellation) is not { } project)
        {
            return NotFound();
        }

        db.Entry(project).Property(p => p.Version).OriginalValue = input.Version;
        return await SaveAsync(project, input, cancellation) is { } problem ? problem : ProjectEditDto.From(project);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellation)
    {
        if (await FindAsync(id, cancellation) is not { } project)
        {
            return NotFound();
        }

        var pictures = project.Images.Select(i => i.FileName).ToList();
        db.Projects.Remove(project);
        await db.SaveChangesAsync(cancellation);

        pictures.ForEach(files.DeleteImage);
        return NoContent();
    }

    [HttpPut("order")]
    public async Task<IActionResult> Reorder(OrderInput input, CancellationToken cancellation)
    {
        var projects = await db.Projects.ToDictionaryAsync(p => p.Id, cancellation);
        if (!TryReorder(projects, input.Ids, (project, position) => project.SortOrder = position))
        {
            return ChangedElsewhere();
        }

        await db.SaveChangesAsync(cancellation);
        return NoContent();
    }

    [HttpPost("{id:int}/images")]
    [RequestSizeLimit(FileStore.MaxImageBytes + 64 * 1024)]
    public async Task<ActionResult<ImageDto[]>> AddImage(
        int id, IFormFile file, [FromForm] ImageInput input, CancellationToken cancellation)
    {
        if (await FindAsync(id, cancellation) is not { } project)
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

    [HttpPut("{id:int}/images/order")]
    public async Task<ActionResult<ImageDto[]>> ReorderImages(int id, OrderInput input, CancellationToken cancellation)
    {
        if (await FindAsync(id, cancellation) is not { } project)
        {
            return NotFound();
        }

        var images = project.Images.ToDictionary(i => i.Id);
        if (!TryReorder(images, input.Ids, (image, position) => image.SortOrder = position))
        {
            return ChangedElsewhere();
        }

        await db.SaveChangesAsync(cancellation);
        return ImageDto.FromAll(project.Images);
    }

    [HttpPut("{id:int}/images/{imageId:int}")]
    public async Task<ActionResult<ImageDto[]>> DescribeImage(int id, int imageId, ImageInput input, CancellationToken cancellation)
    {
        var project = await FindAsync(id, cancellation);
        if (project?.Images.SingleOrDefault(i => i.Id == imageId) is not { } image)
        {
            return NotFound();
        }

        image.AltText = input.AltText.Trim();
        await db.SaveChangesAsync(cancellation);
        return ImageDto.FromAll(project.Images);
    }

    [HttpDelete("{id:int}/images/{imageId:int}")]
    public async Task<ActionResult<ImageDto[]>> DeleteImage(int id, int imageId, CancellationToken cancellation)
    {
        var project = await FindAsync(id, cancellation);
        if (project?.Images.SingleOrDefault(i => i.Id == imageId) is not { } image)
        {
            return NotFound();
        }

        project.Images.Remove(image);
        await db.SaveChangesAsync(cancellation);
        files.DeleteImage(image.FileName);
        return ImageDto.FromAll(project.Images);
    }

    private static bool TryReorder<T>(Dictionary<int, T> items, List<int> ids, Action<T, int> setPosition)
    {
        if (!items.Keys.Order().SequenceEqual(ids.Order()))
        {
            return false;
        }

        for (var i = 0; i < ids.Count; i++)
        {
            setPosition(items[ids[i]], i);
        }

        return true;
    }

    private Task<Project?> FindAsync(int id, CancellationToken cancellation) =>
        db.Projects.Include(p => p.Images).SingleOrDefaultAsync(p => p.Id == id, cancellation);

    private async Task<ActionResult?> SaveAsync(Project project, ProjectInput input, CancellationToken cancellation)
    {
        input.ApplyTo(project);
        project.Version = Guid.NewGuid();
        project.UpdatedUtc = clock.GetUtcNow().UtcDateTime;
        try
        {
            await db.SaveChangesAsync(cancellation);
            return null;
        }
        catch (DbUpdateConcurrencyException)
        {
            return ChangedElsewhere();
        }
        catch (DbUpdateException error) when (error.InnerException is SqliteException { SqliteExtendedErrorCode: SqliteUniqueViolation })
        {
            return Invalid("slug", $"Another project already uses the address \"{project.Slug}\".");
        }
    }
}
