using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Portfolio.Core.Entities;
using Portfolio.Core.Rules;
using Portfolio.Data;
using Portfolio.Web.Models;
using Portfolio.Web.Services;

namespace Portfolio.Web.Controllers.Admin;

public class ProjectsController(PortfolioDbContext db, FileStore files, TimeProvider clock) : AdminController
{
    private const int SqliteUniqueViolation = 2067;

    [HttpGet]
    public async Task<ProjectRowDto[]> List(CancellationToken cancellation)
    {
        var projects = await db.Projects.AsNoTracking().Include(p => p.Images)
            .InDisplayOrder().ToListAsync(cancellation);
        return [.. projects.Select(p => new ProjectRowDto(
            p.Id, p.Slug, p.Name, p.Tagline, p.IsPublished, p.UpdatedUtc, ImageDto.FromAll(p.Images).FirstOrDefault()?.Url))];
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProjectEditDto>> Get(int id, CancellationToken cancellation) =>
        await db.FindProjectAsync(id, cancellation) is { } project ? ProjectEditDto.From(project) : NotFound();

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
        if (await db.FindProjectAsync(id, cancellation) is not { } project)
        {
            return NotFound();
        }

        db.Entry(project).Property(p => p.Version).OriginalValue = input.Version;
        return await SaveAsync(project, input, cancellation) is { } problem ? problem : ProjectEditDto.From(project);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellation)
    {
        if (await db.FindProjectAsync(id, cancellation) is not { } project)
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
        if (!Ordering.TryApply(projects, input.Ids, (project, position) => project.SortOrder = position))
        {
            return ChangedElsewhere();
        }

        await db.SaveChangesAsync(cancellation);
        return NoContent();
    }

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
