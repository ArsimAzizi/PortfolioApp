using Microsoft.EntityFrameworkCore;

namespace Portfolio.Data;

public static class DatabaseSetup
{
    public static async Task<bool> PrepareAsync(PortfolioDbContext db, DateTime nowUtc, CancellationToken cancellation = default)
    {
        await db.Database.MigrateAsync(cancellation);

        if (await db.Profiles.AnyAsync(cancellation))
        {
            return false;
        }

        var profile = SeedContent.Profile();
        profile.Version = Guid.NewGuid();
        db.Profiles.Add(profile);

        var projects = SeedContent.Projects();
        for (var i = 0; i < projects.Count; i++)
        {
            projects[i].SortOrder = i;
            projects[i].IsPublished = true;
            projects[i].UpdatedUtc = nowUtc;
            projects[i].Version = Guid.NewGuid();
            for (var image = 0; image < projects[i].Images.Count; image++)
            {
                projects[i].Images[image].SortOrder = image;
            }
        }

        db.Projects.AddRange(projects);
        await db.SaveChangesAsync(cancellation);
        return true;
    }
}
