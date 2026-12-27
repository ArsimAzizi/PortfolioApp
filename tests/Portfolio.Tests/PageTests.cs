using System.Net;
using Microsoft.EntityFrameworkCore;

namespace Portfolio.Tests;

public class PageTests
{
    [Fact]
    public async Task Each_page_has_its_own_title_and_picture()
    {
        using var site = new TestSite();
        var visitor = site.NewBrowser();

        var home = await (await visitor.GetAsync("/")).Content.ReadAsStringAsync();
        var project = await (await visitor.GetAsync("/projects/attendancetracker")).Content.ReadAsStringAsync();

        Assert.Contains("<title>Arsim Azizi, .NET developer</title>", home);
        Assert.Contains("<title>AttendanceTracker, a project by Arsim Azizi</title>", project);
        Assert.Contains("og:image\" content=\"http://localhost/media/attendance-dashboard.webp\"", project);
        Assert.DoesNotContain("noindex", project);
    }

    [Theory]
    [InlineData("/", "dinemenupro-kitchen.webp")]
    [InlineData("/projects/attendancetracker", "attendance-dashboard.webp")]
    public async Task The_main_picture_is_preloaded(string path, string picture)
    {
        using var site = new TestSite();

        var html = await (await site.NewBrowser().GetAsync(path)).Content.ReadAsStringAsync();

        Assert.Contains($"<link rel=\"preload\" href=\"/media/{picture}\" as=\"image\"", html);
    }

    [Theory]
    [InlineData("/nothing-here")]
    [InlineData("/projects/nothing-here")]
    [InlineData("/projects/dinemenupro/extra")]
    public async Task An_unknown_page_is_a_real_404(string path)
    {
        using var site = new TestSite();
        var answer = await site.NewBrowser().GetAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, answer.StatusCode);
        Assert.Contains("Page not found", await answer.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task A_draft_is_hidden_everywhere_until_it_is_published()
    {
        using var site = new TestSite();
        await site.InDatabaseAsync(db => db.Projects.Where(p => p.Slug == "dinemenupro")
            .ExecuteUpdateAsync(set => set.SetProperty(p => p.IsPublished, false)));
        var visitor = site.NewBrowser();

        Assert.Equal(HttpStatusCode.NotFound, (await visitor.GetAsync("/projects/dinemenupro")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await visitor.GetAsync("/api/projects/dinemenupro")).StatusCode);
        foreach (var path in new[] { "/", "/api/site", "/sitemap.xml" })
        {
            var text = await (await visitor.GetAsync(path)).Content.ReadAsStringAsync();
            Assert.DoesNotContain("/projects/dinemenupro", text);
            Assert.DoesNotContain("\"slug\":\"dinemenupro\"", text);
        }

        var owner = await site.OwnerAsync();
        Assert.Equal(HttpStatusCode.OK, (await owner.GetAsync("/projects/dinemenupro")).StatusCode);
    }

    [Fact]
    public async Task Text_from_the_database_cannot_break_out_of_the_page()
    {
        using var site = new TestSite();
        const string attack = "</script><script>alert(1)</script>";
        await site.InDatabaseAsync(db => db.Profiles.ExecuteUpdateAsync(set => set.SetProperty(p => p.Headline, attack)));

        var html = await (await site.NewBrowser().GetAsync("/")).Content.ReadAsStringAsync();

        Assert.DoesNotContain("<script>alert(1)", html);
    }

    [Fact]
    public async Task A_missing_profile_link_leaves_no_empty_link_behind()
    {
        using var site = new TestSite();
        await site.InDatabaseAsync(db => db.Profiles.ExecuteUpdateAsync(set => set.SetProperty(p => p.LinkedInUrl, (string?)null)));

        var html = await (await site.NewBrowser().GetAsync("/")).Content.ReadAsStringAsync();

        Assert.DoesNotContain(">LinkedIn</a>", html);
        Assert.Contains(">GitHub</a>", html);
    }

    [Fact]
    public async Task The_answers_carry_the_security_headers()
    {
        using var site = new TestSite();
        var answer = await site.NewBrowser().GetAsync("/");

        Assert.Contains("frame-ancestors 'none'", answer.Headers.GetValues("Content-Security-Policy").Single());
        Assert.Equal("nosniff", answer.Headers.GetValues("X-Content-Type-Options").Single());
    }

    [Fact]
    public async Task Pages_are_compressed_but_answers_with_a_form_token_are_not()
    {
        using var site = new TestSite();
        var visitor = site.NewBrowser();
        visitor.Raw.DefaultRequestHeaders.Add("Accept-Encoding", "br");

        Assert.Equal(["br"], (await visitor.GetAsync("/")).Content.Headers.ContentEncoding);

        var session = await visitor.GetAsync("/api/session");
        Assert.Empty(session.Content.Headers.ContentEncoding);
        Assert.True(session.Headers.CacheControl!.NoStore);
    }

    [Fact]
    public async Task The_migrations_match_the_model()
    {
        using var site = new TestSite();
        Assert.False(await site.InDatabaseAsync(db => Task.FromResult(db.Database.HasPendingModelChanges())));
    }

    [Fact]
    public async Task A_restart_keeps_the_content_that_was_edited()
    {
        using var site = new TestSite();
        await site.InDatabaseAsync(db => db.Profiles.ExecuteUpdateAsync(set => set.SetProperty(p => p.Headline, "Edited")));
        await site.InDatabaseAsync(db => db.Projects.Where(p => p.Slug != "dinemenupro").ExecuteDeleteAsync());

        var seededAgain = await site.InDatabaseAsync(db => Portfolio.Data.DatabaseSetup.PrepareAsync(db, DateTime.UtcNow));

        Assert.False(seededAgain);
        Assert.Equal(1, await site.InDatabaseAsync(db => db.Projects.CountAsync()));
        Assert.Equal("Edited", await site.InDatabaseAsync(db => db.Profiles.Select(p => p.Headline).SingleAsync()));
    }
}
