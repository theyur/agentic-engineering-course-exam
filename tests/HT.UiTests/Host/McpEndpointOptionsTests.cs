using System.Net;
using AngleSharp.Html.Dom;
using HT.Ui.Mcp;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace HT.UiTests.Host;

public sealed class McpEndpointOptionsTests
{
    [Theory]
    [InlineData("https://demo.azurewebsites.net", "https://demo.azurewebsites.net")]
    [InlineData("https://demo.azurewebsites.net:443/", "https://demo.azurewebsites.net")]
    [InlineData("https://localhost:7194/", "https://localhost:7194")]
    public void UsesConfiguredHttpsOriginForEndpointAndOriginValidation(string configured, string canonical)
    {
        var settings = new McpEndpointOptions(configured);

        Assert.Equal(canonical + "/mcp", settings.EndpointUri.AbsoluteUri);
        Assert.True(settings.AllowsOrigin(canonical));
        Assert.False(settings.AllowsOrigin("https://untrusted.example.com"));
        Assert.False(settings.AllowsOrigin("http://demo.azurewebsites.net"));
        Assert.False(settings.AllowsOrigin(canonical + "/other"));
    }

    [Theory]
    [InlineData("http://example.com")]
    [InlineData("https://user@example.com")]
    [InlineData("https://@example.com")]
    [InlineData("https://example.com/path")]
    [InlineData("https://example.com/.")]
    [InlineData("https://example.com//")]
    [InlineData(@"https://example.com\")]
    [InlineData("https://example.com?query")]
    [InlineData("https://example.com#fragment")]
    [InlineData("https://example.com:65536")]
    [InlineData("/relative")]
    [InlineData("")]
    [InlineData(null)]
    public void RejectsUnsafeOrAbsentConfiguration(string? origin) =>
        Assert.Throws<InvalidOperationException>(() => new McpEndpointOptions(origin));
}

[Collection(HostCollection.Name)]
public sealed class McpEndpointProfileTests(HostFixture host)
{
    [Fact]
    public async Task ProfileDisplaysTheConfiguredEndpointDespiteHostAndForwardedHost()
    {
        const string email = "mcp-endpoint-profile@example.com";
        const string publicOrigin = "https://demo.azurewebsites.net";

        await host.CreateAccountAsync(email, McpProfileHostTests.Password);
        using var configuredHost = host.WithWebHostBuilder(builder =>
            builder.UseSetting("Mcp:PublicOrigin", publicOrigin));
        using var browser = configuredHost.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false,
        });
        await McpProfileHostTests.SignInAsync(browser, email);

        using var request = new HttpRequestMessage(HttpMethod.Get, "/profile");
        request.Headers.Host = "internal.example.com";
        request.Headers.Add("X-Forwarded-Host", "untrusted.example.com");
        using var response = await browser.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = McpProfileHostTests.Parse(await response.Content.ReadAsStringAsync());
        var field = Assert.IsAssignableFrom<IHtmlInputElement>(html.QuerySelector("#mcp-endpoint"));
        Assert.Equal(publicOrigin + "/mcp", field.Value);
    }
}
