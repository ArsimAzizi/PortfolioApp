using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Time.Testing;
using Portfolio.Core.Entities;
using Portfolio.Data;
using Portfolio.Web.Services;

namespace Portfolio.Tests;

public sealed class TestSite : WebApplicationFactory<Program>
{
    public const string Code = "TEST1-CODE2";
    public const string Email = "owner@example.com";
    public const string Password = "a long enough password";

    private readonly Dictionary<string, string> _settings;

    public TestSite(Dictionary<string, string>? settings = null)
    {
        _settings = new Dictionary<string, string>
        {
            ["Storage:Path"] = Folder,
            ["Setup:Code"] = Code,
            ["Limits:LoginsPerMinute"] = "1000",
            ["Limits:MessagesPerHour"] = "1000",
            ["Limits:ViewsPerMinute"] = "1000"
        };
        foreach (var (key, value) in settings ?? [])
        {
            _settings[key] = value;
        }
    }

    public string Folder { get; } = Directory.CreateTempSubdirectory("portfolio-tests-").FullName;
    public FakeTimeProvider Clock { get; } = new(new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero));
    public FakeMail Mail { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        foreach (var (key, value) in _settings)
        {
            builder.UseSetting(key, value);
        }

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IMailSender>();
            services.AddSingleton<IMailSender>(Mail);

            services.RemoveAll<TimeProvider>();
            services.AddSingleton<TimeProvider>(Clock);
        });
    }

    public Browser NewBrowser(string userAgent = "Mozilla/5.0 Test")
    {
        var client = CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, HandleCookies = true });
        client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", userAgent);
        return new Browser(client);
    }

    public async Task<Browser> OwnerAsync()
    {
        var browser = NewBrowser();
        var answer = await browser.SendAsync(HttpMethod.Post, "/api/session/setup", new { code = Code, email = Email, password = Password });
        if (answer.StatusCode == HttpStatusCode.Conflict)
        {
            answer = await browser.SendAsync(HttpMethod.Post, "/api/session", new { email = Email, password = Password });
        }

        Assert.Equal(HttpStatusCode.NoContent, answer.StatusCode);
        return browser;
    }

    public async Task<T> InDatabaseAsync<T>(Func<PortfolioDbContext, Task<T>> read)
    {
        await using var scope = Services.CreateAsyncScope();
        return await read(scope.ServiceProvider.GetRequiredService<PortfolioDbContext>());
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            try
            {
                Directory.Delete(Folder, recursive: true);
            }
            catch (IOException)
            {
            }
        }
    }
}

public sealed class FakeMail : IMailSender
{
    public bool IsConfigured { get; set; }
    public bool IsBroken { get; set; }
    public string? RefusedSender { get; set; }
    public List<string> Sent { get; } = [];

    public Task SendAsync(ContactMessage message, CancellationToken cancellation)
    {
        if (IsBroken || message.Email == RefusedSender)
        {
            throw new InvalidOperationException("The mail server does not answer.");
        }

        Sent.Add(message.Body);
        return Task.CompletedTask;
    }
}

public sealed class Browser(HttpClient client)
{
    public HttpClient Raw => client;

    public Task<HttpResponseMessage> GetAsync(string path) => client.GetAsync(path);

    public async Task<JsonElement> GetJsonAsync(string path)
    {
        var answer = await client.GetAsync(path);
        Assert.Equal(HttpStatusCode.OK, answer.StatusCode);
        return await answer.Content.ReadFromJsonAsync<JsonElement>();
    }

    public Task<HttpResponseMessage> SendAsync(HttpMethod method, string path, object? body = null) =>
        SendContentAsync(method, path, body is null ? null : JsonContent.Create(body));

    public Task<HttpResponseMessage> UploadAsync(HttpMethod method, string path, byte[] file, string fileName, string? altText = null)
    {
        var part = new ByteArrayContent(file);
        part.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        var form = new MultipartFormDataContent { { part, "file", fileName } };
        if (altText is not null)
        {
            form.Add(new StringContent(altText), "altText");
        }

        return SendContentAsync(method, path, form);
    }

    private async Task<HttpResponseMessage> SendContentAsync(HttpMethod method, string path, HttpContent? content)
    {
        var session = await GetJsonAsync("/api/session");
        var request = new HttpRequestMessage(method, path) { Content = content };
        request.Headers.Add("X-CSRF-TOKEN", session.GetProperty("csrfToken").GetString());
        return await client.SendAsync(request);
    }
}

public static class Answers
{
    public static async Task<string[]> RefusedFieldsAsync(this HttpResponseMessage answer)
    {
        Assert.Equal(HttpStatusCode.BadRequest, answer.StatusCode);
        var problem = await answer.Content.ReadFromJsonAsync<JsonElement>();
        return [.. problem.GetProperty("errors").EnumerateObject().Select(e => e.Name)];
    }
}
