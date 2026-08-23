using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace NetPulse.Cloud.IntegrationTests;

public sealed class PublicSurfaceTests(NetPulseApplicationFactory factory)
    : IClassFixture<NetPulseApplicationFactory>
{
    private readonly HttpClient client = factory.CreateClient(new WebApplicationFactoryClientOptions
    {
        AllowAutoRedirect = false
    });

    [Theory]
    [InlineData("/")]
    [InlineData("/targets")]
    [InlineData("/diagnostics")]
    [InlineData("/about")]
    public async Task Razor_pages_are_available(string path)
    {
        using var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Dashboard_contains_product_and_deployment_identity()
    {
        var html = await client.GetStringAsync("/");

        Assert.Contains("NETPULSE", html, StringComparison.Ordinal);
        Assert.Contains("Integration Test", html, StringComparison.Ordinal);
        Assert.Contains("HTTP probe", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Welcome", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Health_endpoint_returns_stable_contract()
    {
        using var response = await client.GetAsync("/health");
        using var payload = JsonDocument.Parse(await response.Content.ReadAsStreamAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", payload.RootElement.GetProperty("status").GetString());
        Assert.Equal("NetPulse Cloud", payload.RootElement.GetProperty("service").GetString());
        Assert.False(string.IsNullOrWhiteSpace(payload.RootElement.GetProperty("version").GetString()));
    }

    [Fact]
    public async Task Status_endpoint_exposes_allowlisted_metadata()
    {
        using var response = await client.GetAsync("/api/v1/status");
        using var payload = JsonDocument.Parse(await response.Content.ReadAsStreamAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Operational", payload.RootElement.GetProperty("status").GetString());
        Assert.Equal("Integration Test", payload.RootElement.GetProperty("deployment").GetString());
        Assert.True(payload.RootElement.TryGetProperty("timestampUtc", out _));
    }

    [Fact]
    public async Task Public_configuration_does_not_dump_secrets()
    {
        var json = await client.GetStringAsync("/api/v1/config/public");

        Assert.Contains("probeTimeoutSeconds", json, StringComparison.Ordinal);
        Assert.DoesNotContain("connectionString", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("password", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("secret", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Http_probe_rejects_private_target()
    {
        using var response = await client.PostAsJsonAsync(
            "/api/v1/probes/http",
            new { target = "http://127.0.0.1/admin" });
        using var payload = JsonDocument.Parse(await response.Content.ReadAsStreamAsync());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("Probe validation failed", payload.RootElement.GetProperty("title").GetString());
        Assert.True(payload.RootElement.TryGetProperty("errorCode", out _));
    }

    [Fact]
    public async Task Http_probe_returns_fake_result_without_network_access()
    {
        using var response = await client.PostAsJsonAsync(
            "/api/v1/probes/http",
            new { target = "https://example.com" });
        using var payload = JsonDocument.Parse(await response.Content.ReadAsStreamAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", payload.RootElement.GetProperty("outcome").GetString());
        Assert.Equal(204, payload.RootElement.GetProperty("statusCode").GetInt32());
    }

    [Fact]
    public async Task Dns_probe_rejects_invalid_hostname()
    {
        using var response = await client.PostAsJsonAsync(
            "/api/v1/probes/dns",
            new { hostname = "bad_host.example" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Dns_probe_returns_fake_result_without_network_access()
    {
        using var response = await client.PostAsJsonAsync(
            "/api/v1/probes/dns",
            new { hostname = "example.com" });
        using var payload = JsonDocument.Parse(await response.Content.ReadAsStreamAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", payload.RootElement.GetProperty("outcome").GetString());
        Assert.Equal("93.184.216.34", payload.RootElement.GetProperty("addresses")[0].GetString());
    }
}
