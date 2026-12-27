using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;

namespace Portfolio.Tests;

public class ProjectAdminTests
{
    private static JsonObject NewProject(string name = "Work Planner") => new()
    {
        ["name"] = name,
        ["tagline"] = "Plans the week",
        ["summary"] = "A small app.",
        ["accent"] = "#aabbcc",
        ["isPublished"] = true,
        ["technologies"] = new JsonArray("C#", "React"),
        ["highlights"] = new JsonArray(new JsonObject { ["title"] = "Fast", ["text"] = "It is quick." }),
        ["layers"] = new JsonArray()
    };

    private static async Task<JsonObject> OpenAsync(Browser owner, int id) =>
        JsonNode.Parse(await (await owner.GetAsync($"/api/admin/projects/{id}")).Content.ReadAsStringAsync())!.AsObject();

    private static async Task<int> CreateAsync(Browser owner, JsonObject project)
    {
        var answer = await owner.SendAsync(HttpMethod.Post, "/api/admin/projects", project);
        Assert.Equal(HttpStatusCode.Created, answer.StatusCode);
        return (await answer.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();
    }

    [Fact]
    public async Task A_new_project_appears_on_the_site_after_the_others()
    {
        using var site = new TestSite();
        var owner = await site.OwnerAsync();
        await CreateAsync(owner, NewProject());

        var projects = (await site.NewBrowser().GetJsonAsync("/api/site")).GetProperty("projects");
        var last = projects[projects.GetArrayLength() - 1];

        Assert.Equal("work-planner", last.GetProperty("slug").GetString());
        Assert.Equal("#AABBCC", last.GetProperty("accent").GetString());
        var page = await site.NewBrowser().GetJsonAsync("/api/projects/work-planner");
        Assert.Equal("Fast", page.GetProperty("highlights")[0].GetProperty("title").GetString());
    }

    [Fact]
    public async Task Editing_replaces_the_lists_inside_the_project()
    {
        using var site = new TestSite();
        var owner = await site.OwnerAsync();
        var id = await CreateAsync(owner, NewProject());

        var project = await OpenAsync(owner, id);
        project["technologies"] = new JsonArray("Go");
        project["highlights"] = new JsonArray(
            new JsonObject { ["title"] = "One", ["text"] = "1" }, new JsonObject { ["title"] = "Two", ["text"] = "2" });
        Assert.Equal(HttpStatusCode.OK, (await owner.SendAsync(HttpMethod.Put, $"/api/admin/projects/{id}", project)).StatusCode);

        var saved = await OpenAsync(owner, id);
        Assert.Equal("Go", saved["technologies"]!.AsArray().Single()!.GetValue<string>());
        Assert.Equal(["One", "Two"], saved["highlights"]!.AsArray().Select(h => h!["title"]!.GetValue<string>()));
    }

    [Fact]
    public async Task The_second_of_two_open_tabs_cannot_overwrite_the_first()
    {
        using var site = new TestSite();
        var owner = await site.OwnerAsync();
        var id = await CreateAsync(owner, NewProject());
        var firstTab = await OpenAsync(owner, id);
        var secondTab = await OpenAsync(owner, id);

        firstTab["tagline"] = "From the first tab";
        secondTab["tagline"] = "From the second tab";
        var first = await owner.SendAsync(HttpMethod.Put, $"/api/admin/projects/{id}", firstTab);
        var second = await owner.SendAsync(HttpMethod.Put, $"/api/admin/projects/{id}", secondTab);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
        Assert.Equal("From the first tab", (await OpenAsync(owner, id))["tagline"]!.GetValue<string>());
    }

    [Fact]
    public async Task Two_projects_cannot_share_an_address()
    {
        using var site = new TestSite();
        var owner = await site.OwnerAsync();
        var answer = await owner.SendAsync(HttpMethod.Post, "/api/admin/projects", NewProject("DineMenuPro"));
        Assert.Equal(["slug"], await answer.RefusedFieldsAsync());
    }

    [Theory]
    [InlineData("repoUrl", "javascript:alert(1)")]
    [InlineData("liveUrl", "example.com")]
    [InlineData("accent", "red; background: url(x)")]
    [InlineData("name", "")]
    public async Task A_bad_value_names_its_field(string field, string value)
    {
        using var site = new TestSite();
        var owner = await site.OwnerAsync();
        var project = NewProject();
        project["slug"] = "fine";
        project[field] = value;
        Assert.Equal([field], await (await owner.SendAsync(HttpMethod.Post, "/api/admin/projects", project)).RefusedFieldsAsync());
    }

    [Fact]
    public async Task The_order_can_be_changed_but_not_with_an_old_list()
    {
        using var site = new TestSite();
        var owner = await site.OwnerAsync();
        var ids = await site.InDatabaseAsync(db => db.Projects.OrderBy(p => p.SortOrder).Select(p => p.Id).ToListAsync());
        ids.Reverse();

        Assert.Equal(HttpStatusCode.NoContent, (await owner.SendAsync(HttpMethod.Put, "/api/admin/projects/order", new { ids })).StatusCode);
        Assert.Equal("jobapplicationtracker", (await owner.GetJsonAsync("/api/site")).GetProperty("projects")[0].GetProperty("slug").GetString());

        var tooShort = await owner.SendAsync(HttpMethod.Put, "/api/admin/projects/order", new { ids = ids.Take(2) });
        Assert.Equal(HttpStatusCode.Conflict, tooShort.StatusCode);
    }

    [Fact]
    public async Task A_picture_is_stored_under_a_new_name_served_and_deleted_with_its_project()
    {
        using var site = new TestSite();
        var owner = await site.OwnerAsync();
        var id = await CreateAsync(owner, NewProject());

        var answer = await owner.UploadAsync(HttpMethod.Post, $"/api/admin/projects/{id}/images", Pictures.Jpeg, "../../evil.png", "A test picture");
        Assert.Equal(HttpStatusCode.OK, answer.StatusCode);
        var image = (await answer.Content.ReadFromJsonAsync<JsonElement>())[0];
        var url = image.GetProperty("url").GetString()!;

        Assert.Matches("^/media/[0-9a-f]{32}\\.jpg$", url);
        Assert.Equal(3, image.GetProperty("width").GetInt32());
        var served = await site.NewBrowser().GetAsync(url);
        Assert.Equal("image/jpeg", served.Content.Headers.ContentType!.MediaType);

        await owner.SendAsync(HttpMethod.Delete, $"/api/admin/projects/{id}");
        Assert.False(File.Exists(Path.Combine(site.Folder, "media", Path.GetFileName(url))));
    }

    [Fact]
    public async Task A_file_that_only_pretends_to_be_a_picture_is_refused()
    {
        using var site = new TestSite();
        var owner = await site.OwnerAsync();
        var id = await CreateAsync(owner, NewProject());
        var before = Directory.GetFiles(Path.Combine(site.Folder, "media")).Length;

        var page = Encoding.UTF8.GetBytes("<html><script>alert(1)</script></html>");
        var answer = await owner.UploadAsync(HttpMethod.Post, $"/api/admin/projects/{id}/images", page, "photo.png", "A picture");

        Assert.Equal(["file"], await answer.RefusedFieldsAsync());
        Assert.Equal(before, Directory.GetFiles(Path.Combine(site.Folder, "media")).Length);
    }

    [Fact]
    public async Task A_picture_needs_a_description()
    {
        using var site = new TestSite();
        var owner = await site.OwnerAsync();
        var id = await CreateAsync(owner, NewProject());
        var answer = await owner.UploadAsync(HttpMethod.Post, $"/api/admin/projects/{id}/images", Pictures.Png, "a.png");
        Assert.Equal(["altText"], await answer.RefusedFieldsAsync());
    }
}
