using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Portfolio.Core.Entities;
using Portfolio.Core.Rules;

namespace Portfolio.Data;

public class PortfolioDbContext(DbContextOptions<PortfolioDbContext> options)
    : IdentityUserContext<IdentityUser>(options)
{
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectImage> ProjectImages => Set<ProjectImage>();
    public DbSet<SiteProfile> Profiles => Set<SiteProfile>();
    public DbSet<ContactMessage> Messages => Set<ContactMessage>();
    public DbSet<DailyView> DailyViews => Set<DailyView>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcConverter>();
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Project>(project =>
        {
            project.Property(p => p.Slug).HasMaxLength(Slug.MaxLength);
            project.HasIndex(p => p.Slug).IsUnique();
            project.Property(p => p.Name).HasMaxLength(100);
            project.Property(p => p.Accent).HasMaxLength(7);
            project.Property(p => p.Version).IsConcurrencyToken();
            project.HasMany(p => p.Images).WithOne().HasForeignKey(i => i.ProjectId).OnDelete(DeleteBehavior.Cascade);

            project.ComplexCollection(p => p.Highlights, list => list.ToJson().IsRequired(false));
            project.ComplexCollection(p => p.Layers, list => list.ToJson().IsRequired(false));
        });

        builder.Entity<SiteProfile>(profile =>
        {
            profile.Property(p => p.Id).ValueGeneratedNever();
            profile.ToTable(table => table.HasCheckConstraint("CK_Profiles_SingleRow", "\"Id\" = 1"));
            profile.Property(p => p.Version).IsConcurrencyToken();
            profile.ComplexCollection(p => p.Principles, list => list.ToJson().IsRequired(false));
            profile.ComplexCollection(p => p.Skills, list => list.ToJson().IsRequired(false));
            profile.ComplexCollection(p => p.Education, list => list.ToJson().IsRequired(false));
            profile.ComplexCollection(p => p.Languages, list => list.ToJson().IsRequired(false));
            profile.ComplexCollection(p => p.WorkLog, list => list.ToJson().IsRequired(false));
        });

        builder.Entity<ContactMessage>().HasIndex(m => new { m.IsArchived, m.ReceivedUtc });
        builder.Entity<DailyView>().HasKey(v => new { v.Day, v.Path });
    }

    private sealed class UtcConverter() : ValueConverter<DateTime, DateTime>(
        value => value,
        value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
}
