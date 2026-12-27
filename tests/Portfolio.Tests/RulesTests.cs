using System.Net;
using Portfolio.Core.Rules;
using Portfolio.Web.Services;

namespace Portfolio.Tests;

public class RulesTests
{
    [Theory]
    [InlineData("DineMenuPro", "dinemenupro")]
    [InlineData("  Çmimi & Menu 2!  ", "cmimi-menu-2")]
    [InlineData("Shërbim për të gjithë", "sherbim-per-te-gjithe")]
    [InlineData("C# / .NET", "c-net")]
    [InlineData("../../etc/passwd", "etc-passwd")]
    [InlineData("Мени", "")]
    [InlineData(null, "")]
    public void A_name_becomes_an_address(string? name, string expected) => Assert.Equal(expected, Slug.From(name));

    [Fact]
    public void A_long_name_is_cut_without_a_dash_at_the_end()
    {
        var slug = Slug.From(new string('a', 79) + " more");
        Assert.Equal(79, slug.Length);
        Assert.True(Slug.IsValid(slug));
    }

    [Theory]
    [InlineData("https://github.com/ArsimAzizi", true)]
    [InlineData("http://localhost:5080", true)]
    [InlineData("javascript:alert(1)", false)]
    [InlineData("data:text/html,<script>", false)]
    [InlineData("//evil.example", false)]
    [InlineData("github.com/ArsimAzizi", false)]
    public void Only_web_addresses_are_safe_links(string url, bool safe) => Assert.Equal(safe, WebAddress.IsSafe(url));

    [Fact]
    public void The_size_is_read_from_the_bytes_of_every_picture_type()
    {
        Assert.Equal(new ImageInfo(".png", "image/png", 3, 2), ImageInfo.Read(Pictures.Png));
        Assert.Equal(new ImageInfo(".jpg", "image/jpeg", 3, 2), ImageInfo.Read(Pictures.Jpeg));
        Assert.Equal(new ImageInfo(".webp", "image/webp", 3, 2), ImageInfo.Read(Pictures.WebPLossy));
        Assert.Equal(new ImageInfo(".webp", "image/webp", 3, 2), ImageInfo.Read(Pictures.WebPLossless));
    }

    [Fact]
    public void A_cut_off_file_is_refused_at_every_length_and_never_crashes()
    {
        foreach (var picture in new[] { Pictures.Png, Pictures.Jpeg, Pictures.WebPLossy, Pictures.WebPLossless })
        {
            for (var length = 0; length < 20; length++)
            {
                Assert.Null(ImageInfo.Read(picture.AsSpan(0, length)));
            }

            for (var length = 20; length < picture.Length; length++)
            {
                ImageInfo.Read(picture.AsSpan(0, length));
            }
        }
    }

    [Fact]
    public void Two_addresses_of_one_IPv6_customer_count_as_one_visitor()
    {
        Assert.Equal(
            RateLimits.VisitorKey(IPAddress.Parse("2001:db8:1:2::1")),
            RateLimits.VisitorKey(IPAddress.Parse("2001:db8:1:2:ffff::9")));
        Assert.NotEqual(
            RateLimits.VisitorKey(IPAddress.Parse("2001:db8:1:2::1")),
            RateLimits.VisitorKey(IPAddress.Parse("2001:db8:1:3::1")));
        Assert.Equal("10.0.0.1", RateLimits.VisitorKey(IPAddress.Parse("::ffff:10.0.0.1")));
    }
}
