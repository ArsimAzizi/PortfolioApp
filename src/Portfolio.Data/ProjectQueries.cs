using Microsoft.EntityFrameworkCore;
using Portfolio.Core.Entities;

namespace Portfolio.Data;

public static class ProjectQueries
{
    public static Task<Project?> FindProjectAsync(this PortfolioDbContext db, int id, CancellationToken cancellation) =>
        db.Projects.Include(p => p.Images).SingleOrDefaultAsync(p => p.Id == id, cancellation);

    public static IQueryable<Project> InDisplayOrder(this IQueryable<Project> projects) =>
        projects.OrderBy(p => p.SortOrder).ThenBy(p => p.Id);
}
