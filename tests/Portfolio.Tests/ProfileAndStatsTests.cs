using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using Portfolio.Web.Services;

namespace Portfolio.Tests;

public class ProfileAndStatsTests
{
    [Fact]
    public async Task The_profile_can_be_opened_changed_and_saved_and_an_old_copy_is_refused()
    {
        using var site = new TestSite();
        var owner = await site.OwnerAsync();
        var text = await (await owner.GetAsync("/api/admin/profile")).Content.ReadAsStringAsync();
        var profile = JsonNode.Parse(text)!.AsObject();
        profile["publicEmail"] = "hello@example.com";
        profile["languages"]!.AsArray().Add(new JsonObject { ["name"] = "German", ["level"] = "A1" });

        Assert.Equal(HttpStatusCode.OK, (await owner.SendAsync(HttpMethod.Put, "/api/admin/profile", profile)).StatusCode);
        var shown = await site.NewBrowser().GetJsonAsync("/api/site");
        Assert.Equal("hello@example.com", shown.GetProperty("publicEmail").GetString());
        Assert.Equal(3, shown.GetProperty("languages").GetArrayLength());

        var again = await owner.SendAsync(HttpMethod.Put, "/api/admin/profile", JsonNode.Parse(text));
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
    }

    [Fact]
    public async Task An_error_inside_a_list_names_the_row()
    {
        using var site = new TestSite();
        var owner = await site.OwnerAsync();
        var profile = JsonNode.Parse(await (await owner.GetAsync("/api/admin/profile")).Content.ReadAsStringAsync())!.AsObject();
        profile["skills"]![1]!["items"] = "";

        var answer = await owner.SendAsync(HttpMethod.Put, "/api/admin/profile", profile);
        Assert.Equal(["skills[1].items"], await answer.RefusedFieldsAsync());
    }

    [Fact]
    public async Task The_CV_can_be_replaced_with_a_PDF_only()
    {
        using var site = new TestSite();
        var owner = await site.OwnerAsync();

        var fake = await owner.UploadAsync(HttpMethod.Put, "/api/admin/profile/cv", Pictures.Png, "cv.pdf");
        Assert.Equal(["file"], await fake.RefusedFieldsAsync());

        var large = await owner.UploadAsync(HttpMethod.Put, "/api/admin/profile/cv", new byte[FileStore.MaxCvBytes + 1], "cv.pdf");
        Assert.Equal(["file"], await large.RefusedFieldsAsync());

        var real = await owner.UploadAsync(HttpMethod.Put, "/api/admin/profile/cv", Encoding.ASCII.GetBytes("%PDF-1.7 new"), "cv.pdf");
        Assert.Equal(HttpStatusCode.NoContent, real.StatusCode);

        var download = await site.NewBrowser().GetAsync("/cv");
        Assert.Equal("Arsim-Azizi-Portfolio.pdf", download.Content.Headers.ContentDisposition!.FileName);
        Assert.Equal("%PDF-1.7 new", await download.Content.ReadAsStringAsync());
        Assert.Single(Directory.GetFiles(Path.Combine(site.Folder, "documents")));
    }

    [Fact]
    public async Task Fifty_visitors_at_the_same_moment_are_all_counted()
    {
        using var site = new TestSite();
        var visitor = site.NewBrowser();
        await visitor.GetAsync("/healthz");

        await Task.WhenAll(Enumerable.Range(0, 50).Select(_ =>
            visitor.Raw.PostAsync("/api/views", new StringContent("{\"path\":\"/\"}", Encoding.UTF8, "application/json"))));

        Assert.Equal(50, await site.InDatabaseAsync(db => db.DailyViews.Where(v => v.Path == "/").SumAsync(v => v.Count)));
    }

    [Fact]
    public async Task Bots_the_owner_and_invented_addresses_are_not_counted()
    {
        using var site = new TestSite();
        var owner = await site.OwnerAsync();
        await owner.SendAsync(HttpMethod.Post, "/api/views", new { path = "/" });
        await site.NewBrowser("Googlebot/2.1").SendAsync(HttpMethod.Post, "/api/views", new { path = "/" });
        await site.NewBrowser().SendAsync(HttpMethod.Post, "/api/views", new { path = "/made-up" });
        await site.NewBrowser().SendAsync(HttpMethod.Post, "/api/views", new { path = "/cv" });
        Assert.Equal(0, await site.InDatabaseAsync(db => db.DailyViews.CountAsync()));
    }

    [Fact]
    public async Task The_numbers_cover_the_chosen_days_and_keep_the_CV_apart()
    {
        using var site = new TestSite();
        var visitor = site.NewBrowser();
        await visitor.SendAsync(HttpMethod.Post, "/api/views", new { path = "/" });
        site.Clock.Advance(TimeSpan.FromDays(6));
        await visitor.SendAsync(HttpMethod.Post, "/api/views", new { path = "/projects/dinemenupro" });
        await visitor.GetAsync("/cv");
        var owner = await site.OwnerAsync();

        var week = await owner.GetJsonAsync("/api/admin/stats?days=7");
        Assert.Equal(2, week.GetProperty("totalViews").GetInt32());
        Assert.Equal(1, week.GetProperty("cvDownloads").GetInt32());
        Assert.Equal(7, week.GetProperty("byDay").GetArrayLength());

        site.Clock.Advance(TimeSpan.FromDays(1));
        Assert.Equal(1, (await owner.GetJsonAsync("/api/admin/stats?days=7")).GetProperty("totalViews").GetInt32());
    }
}
