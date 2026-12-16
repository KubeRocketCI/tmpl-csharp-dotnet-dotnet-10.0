using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace aspnetapp.Tests;

public class PagesTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public PagesTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/Privacy")]
    public async Task Get_PageRoute_ReturnsHtml(string url)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html; charset=utf-8", response.Content.Headers.ContentType?.ToString());
    }

    [Fact]
    public async Task Get_Index_ShowsWelcomeHeading()
    {
        var body = await _client.GetStringAsync("/");

        Assert.Contains("<h1 class=\"display-4\">Welcome</h1>", body);
    }

    [Fact]
    public async Task Get_Privacy_ShowsPrivacyHeading()
    {
        var body = await _client.GetStringAsync("/Privacy");

        Assert.Contains("Privacy Policy", body);
    }

    [Theory]
    [InlineData("/css/site.css")]
    [InlineData("/js/site.js")]
    [InlineData("/lib/bootstrap/dist/css/bootstrap.min.css")]
    public async Task Get_StaticFile_IsServed(string url)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Get_UnknownRoute_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/no-such-page");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
