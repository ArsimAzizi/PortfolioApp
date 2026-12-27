using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Portfolio.Tests;

public class OwnerTests
{
    [Fact]
    public async Task Only_somebody_with_the_code_can_become_the_owner_and_only_once()
    {
        using var site = new TestSite();
        var stranger = site.NewBrowser();
        Assert.True((await stranger.GetJsonAsync("/api/session")).GetProperty("needsSetup").GetBoolean());

        var guess = await stranger.SendAsync(HttpMethod.Post, "/api/session/setup",
            new { code = "WRONG-CODE1", email = "thief@example.com", password = TestSite.Password });
        Assert.Equal(["code"], await guess.RefusedFieldsAsync());

        await site.OwnerAsync();
        var second = await stranger.SendAsync(HttpMethod.Post, "/api/session/setup",
            new { code = TestSite.Code, email = "thief@example.com", password = TestSite.Password });
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task A_short_password_is_refused()
    {
        using var site = new TestSite();
        var answer = await site.NewBrowser().SendAsync(HttpMethod.Post, "/api/session/setup",
            new { code = TestSite.Code, email = TestSite.Email, password = "Short1!" });
        Assert.Equal(["password"], await answer.RefusedFieldsAsync());
    }

    [Fact]
    public async Task Signing_in_and_out_works_and_five_wrong_passwords_lock_the_account()
    {
        using var site = new TestSite();
        var owner = await site.OwnerAsync();
        Assert.True((await owner.GetJsonAsync("/api/session")).GetProperty("signedIn").GetBoolean());

        Assert.Equal(HttpStatusCode.NoContent, (await owner.SendAsync(HttpMethod.Delete, "/api/session")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await owner.GetAsync("/api/admin/projects")).StatusCode);

        var visitor = site.NewBrowser();
        for (var i = 0; i < 5; i++)
        {
            var wrong = await visitor.SendAsync(HttpMethod.Post, "/api/session", new { email = TestSite.Email, password = "wrong password" });
            Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);
        }

        var right = await visitor.SendAsync(HttpMethod.Post, "/api/session", new { email = TestSite.Email, password = TestSite.Password });
        Assert.Equal(HttpStatusCode.Unauthorized, right.StatusCode);
    }

    [Fact]
    public async Task Login_tries_are_limited_for_each_visitor()
    {
        using var site = new TestSite(new() { ["Limits:LoginsPerMinute"] = "3" });
        var visitor = site.NewBrowser();
        HttpStatusCode last = default;
        for (var i = 0; i < 4; i++)
        {
            last = (await visitor.SendAsync(HttpMethod.Post, "/api/session", new { email = $"{i}@example.com", password = "x" })).StatusCode;
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, last);
    }

    [Fact]
    public async Task The_password_can_be_changed_with_the_current_one()
    {
        using var site = new TestSite();
        var owner = await site.OwnerAsync();

        var wrong = await owner.SendAsync(HttpMethod.Put, "/api/session/password", new { currentPassword = "nope", newPassword = "another long password" });
        Assert.Equal(["currentPassword"], await wrong.RefusedFieldsAsync());

        var right = await owner.SendAsync(HttpMethod.Put, "/api/session/password", new { currentPassword = TestSite.Password, newPassword = "another long password" });
        Assert.Equal(HttpStatusCode.NoContent, right.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await owner.GetAsync("/api/admin/projects")).StatusCode);

        var newLogin = await site.NewBrowser().SendAsync(HttpMethod.Post, "/api/session", new { email = TestSite.Email, password = "another long password" });
        Assert.Equal(HttpStatusCode.NoContent, newLogin.StatusCode);
    }

    [Fact]
    public async Task Every_admin_address_refuses_a_visitor()
    {
        using var site = new TestSite();
        var visitor = site.NewBrowser();
        var endpoints = site.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>()
            .Where(e => e.RoutePattern.RawText?.StartsWith("api/admin", StringComparison.OrdinalIgnoreCase) == true)
            .ToList();
        Assert.True(endpoints.Count >= 18, $"Only {endpoints.Count} admin addresses were found.");

        foreach (var endpoint in endpoints)
        {
            Assert.NotEmpty(endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>());
            var path = "/" + endpoint.RoutePattern.RawText!.Replace("{id:int}", "1").Replace("{imageId:int}", "1");
            foreach (var method in endpoint.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods)
            {
                var takesFile = endpoint.Metadata.GetMetadata<ActionDescriptor>()!.Parameters.Any(p => p.ParameterType == typeof(IFormFile));
                var answer = takesFile
                    ? await visitor.UploadAsync(new HttpMethod(method), path, Pictures.Png, "a.png", "A picture")
                    : await visitor.SendAsync(new HttpMethod(method), path);
                Assert.True(answer.StatusCode == HttpStatusCode.Unauthorized, $"{method} {path} answered {answer.StatusCode}");
            }
        }
    }
}
