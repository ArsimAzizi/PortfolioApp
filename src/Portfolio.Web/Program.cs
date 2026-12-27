using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Web.Services;
using Portfolio.Web.Startup;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;

services.Configure<StorageOptions>(configuration.GetSection("Storage"));
services.Configure<SetupOptions>(configuration.GetSection("Setup"));
services.Configure<SmtpOptions>(configuration.GetSection("Smtp"));
services.Configure<LimitOptions>(configuration.GetSection("Limits"));

services.AddSingleton(TimeProvider.System);
services.AddSingleton<FileStore>();
services.AddSingleton<ViteManifest>();
services.AddSingleton<SetupCode>();
services.AddSingleton<IMailSender, SmtpMailSender>();
services.AddSingleton<MessageNotifier>();
services.AddHostedService(provider => provider.GetRequiredService<MessageNotifier>());
services.AddScoped<PublicContent>();
services.AddScoped<ViewCounter>();

services.AddDbContext<PortfolioDbContext>((provider, options) =>
    options.UseSqlite($"Data Source={provider.GetRequiredService<FileStore>().DatabaseFile}"));
services.AddOwnerLogin(builder.Environment);
services.AddControllersWithViews(options =>
{
    options.Filters.Add<AutoValidateAntiforgeryTokenAttribute>();
    options.Filters.Add(new CsrfFailureFilter());
    options.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider());
});
services.AddProblemDetails();
services.AddRateLimits();
services.AddHealthChecks();
services.AddStaticFileCompression();

var isBehindProxy = configuration.GetValue<bool>("Proxy:TrustForwardedHeaders");
if (isBehindProxy)
{
    services.AddTrustedProxy();
}

var app = builder.Build();

await app.PrepareDatabaseAsync();
if (args.Contains("reset-owner"))
{
    await app.ResetOwnerAsync();
    return;
}

await app.AnnounceSetupCodeAsync();

if (isBehindProxy)
{
    app.UseForwardedHeaders();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler();
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseSecurityHeaders();
app.UseResponseCompression();
app.UseSiteFiles(app.Services.GetRequiredService<FileStore>());

app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/healthz");
app.MapFallback("/api/{**path}", () => Results.Problem(statusCode: StatusCodes.Status404NotFound));
app.MapFallbackToController("Missing", "Site");

await app.RunAsync();

public partial class Program;
