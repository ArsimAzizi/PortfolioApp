using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Web.Services;

namespace Portfolio.Web.Startup;

public static class DatabaseStartup
{
    public static async Task PrepareDatabaseAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<PortfolioDbContext>();
        if (await DatabaseSetup.PrepareAsync(db, DateTime.UtcNow))
        {
            app.Services.GetRequiredService<FileStore>().CopySeedFiles(Path.Combine(AppContext.BaseDirectory, "SeedFiles"));
        }
    }

    public static async Task ResetOwnerAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<PortfolioDbContext>().Users.ExecuteDeleteAsync();
        Console.WriteLine("The owner account is deleted. Your projects and messages are untouched.");
        Console.WriteLine("Start the app again and open /admin to create a new account.");
    }

    public static async Task AnnounceSetupCodeAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        if (!await scope.ServiceProvider.GetRequiredService<PortfolioDbContext>().Users.AnyAsync())
        {
            app.Logger.LogWarning(
                "This site has no owner yet. Open /admin and use this setup code: {Code}",
                app.Services.GetRequiredService<SetupCode>().Value);
        }
    }
}
