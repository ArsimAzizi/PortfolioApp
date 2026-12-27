using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Portfolio.Web.Services;

namespace Portfolio.Tests;

public class ContactTests
{
    private static object Message(string name = "Dana Reed", string email = "dana@example.com", string body = "We have a role for you.", string? website = null) =>
        new { name, email, body, website };

    [Fact]
    public async Task A_message_reaches_the_inbox()
    {
        using var site = new TestSite();
        var sent = await site.NewBrowser().SendAsync(HttpMethod.Post, "/api/messages", Message());
        Assert.Equal(HttpStatusCode.Accepted, sent.StatusCode);

        var owner = await site.OwnerAsync();
        var inbox = await owner.GetJsonAsync("/api/admin/messages");

        Assert.Equal("dana@example.com", inbox[0].GetProperty("email").GetString());
        Assert.False(inbox[0].GetProperty("isRead").GetBoolean());
        Assert.EndsWith("Z", inbox[0].GetProperty("receivedUtc").GetString());
    }

    [Fact]
    public async Task A_request_without_the_form_token_is_refused_and_marked()
    {
        using var site = new TestSite();
        var answer = await site.NewBrowser().Raw.PostAsJsonAsync("/api/messages", Message());

        Assert.Equal(HttpStatusCode.BadRequest, answer.StatusCode);
        Assert.Equal("csrf", (await answer.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("type").GetString());
        Assert.Equal(0, await site.InDatabaseAsync(db => db.Messages.CountAsync()));
    }

    [Theory]
    [InlineData("", "dana@example.com", "We have a role for you.", "name")]
    [InlineData("Dana\r\nBcc: all@example.com", "dana@example.com", "We have a role for you.", "name")]
    [InlineData("Dana", "not-an-email", "We have a role for you.", "email")]
    [InlineData("Dana", "a@example.com,b@example.com", "We have a role for you.", "email")]
    [InlineData("Dana", "dana@example.com", "Hi", "body")]
    public async Task A_bad_message_names_the_field(string name, string email, string body, string field)
    {
        using var site = new TestSite();
        var answer = await site.NewBrowser().SendAsync(HttpMethod.Post, "/api/messages", Message(name, email, body));

        Assert.Equal([field], await answer.RefusedFieldsAsync());
    }

    [Fact]
    public async Task A_bot_that_fills_the_hidden_field_is_dropped_without_being_told()
    {
        using var site = new TestSite();
        var answer = await site.NewBrowser().SendAsync(HttpMethod.Post, "/api/messages", Message(website: "http://spam.example"));

        Assert.Equal(HttpStatusCode.Accepted, answer.StatusCode);
        Assert.Equal(0, await site.InDatabaseAsync(db => db.Messages.CountAsync()));
    }

    [Fact]
    public async Task One_visitor_cannot_flood_the_inbox()
    {
        using var site = new TestSite(new() { ["Limits:MessagesPerHour"] = "2" });
        var visitor = site.NewBrowser();

        await visitor.SendAsync(HttpMethod.Post, "/api/messages", Message());
        await visitor.SendAsync(HttpMethod.Post, "/api/messages", Message());
        var third = await visitor.SendAsync(HttpMethod.Post, "/api/messages", Message());

        Assert.Equal(HttpStatusCode.TooManyRequests, third.StatusCode);
        Assert.Contains("Too many tries", await third.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task A_broken_mail_server_loses_nothing_and_no_email_is_sent_twice()
    {
        using var site = new TestSite();
        await site.NewBrowser().SendAsync(HttpMethod.Post, "/api/messages", Message());
        var notifier = site.Services.GetRequiredService<MessageNotifier>();

        site.Mail.IsBroken = true;
        Assert.Equal(0, await notifier.SendPendingAsync(default));

        site.Mail.IsBroken = false;
        Assert.Equal(1, await notifier.SendPendingAsync(default));
        Assert.Equal(0, await notifier.SendPendingAsync(default));
        Assert.Equal(["We have a role for you."], site.Mail.Sent);
    }

    [Fact]
    public async Task One_message_that_cannot_be_sent_does_not_hold_back_the_others()
    {
        using var site = new TestSite();
        site.Mail.RefusedSender = "refused@example.com";
        await site.NewBrowser().SendAsync(HttpMethod.Post, "/api/messages", Message(email: "refused@example.com", body: "This one is refused."));
        await site.NewBrowser().SendAsync(HttpMethod.Post, "/api/messages", Message());

        Assert.Equal(1, await site.Services.GetRequiredService<MessageNotifier>().SendPendingAsync(default));
        Assert.Equal(["We have a role for you."], site.Mail.Sent);
    }

    [Fact]
    public async Task The_owner_can_read_archive_and_delete_a_message()
    {
        using var site = new TestSite();
        await site.NewBrowser().SendAsync(HttpMethod.Post, "/api/messages", Message());
        var owner = await site.OwnerAsync();
        var id = (await owner.GetJsonAsync("/api/admin/messages"))[0].GetProperty("id").GetInt32();
        Assert.Equal(1, (await owner.GetJsonAsync("/api/admin/stats")).GetProperty("unreadMessages").GetInt32());

        await owner.SendAsync(HttpMethod.Put, $"/api/admin/messages/{id}/read", true);
        Assert.Equal(0, (await owner.GetJsonAsync("/api/admin/stats")).GetProperty("unreadMessages").GetInt32());

        await owner.SendAsync(HttpMethod.Put, $"/api/admin/messages/{id}/archived", true);
        Assert.Equal(0, (await owner.GetJsonAsync("/api/admin/messages")).GetArrayLength());
        Assert.Equal(1, (await owner.GetJsonAsync("/api/admin/messages?archived=true")).GetArrayLength());

        Assert.Equal(HttpStatusCode.NoContent, (await owner.SendAsync(HttpMethod.Delete, $"/api/admin/messages/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await owner.SendAsync(HttpMethod.Delete, $"/api/admin/messages/{id}")).StatusCode);
    }
}
