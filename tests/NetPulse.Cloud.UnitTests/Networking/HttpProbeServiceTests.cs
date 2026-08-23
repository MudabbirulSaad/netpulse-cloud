using System.Net;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NetPulse.Cloud.Core.Configuration;
using NetPulse.Cloud.Core.Models;
using NetPulse.Cloud.Infrastructure.Networking;
using NetPulse.Cloud.UnitTests.Support;

namespace NetPulse.Cloud.UnitTests.Networking;

public sealed class HttpProbeServiceTests
{
    [Fact]
    public async Task ProbeAsync_maps_successful_response()
    {
        using var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.NoContent));
        var service = CreateService(handler);

        var result = await service.ProbeAsync(new Uri("https://example.com/status"));

        Assert.Equal(ProbeOutcome.Healthy, result.Outcome);
        Assert.Equal(204, result.StatusCode);
        Assert.Null(result.ErrorCode);
        Assert.Equal("https://example.com/status", result.Target);
    }

    [Fact]
    public async Task ProbeAsync_maps_http_error_as_reachable_degraded_result()
    {
        using var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
        var service = CreateService(handler);

        var result = await service.ProbeAsync(new Uri("https://example.com/"));

        Assert.Equal(ProbeOutcome.Degraded, result.Outcome);
        Assert.Equal(503, result.StatusCode);
        Assert.Null(result.ErrorCode);
    }

    [Fact]
    public async Task ProbeAsync_rejects_hostname_resolving_to_private_address_before_http_request()
    {
        using var handler = new StubHttpMessageHandler(_ => throw new InvalidOperationException("HTTP must not be called."));
        var resolver = new StubHostAddressResolver([IPAddress.Parse("10.0.0.1")]);
        var service = CreateService(handler, resolver);

        var result = await service.ProbeAsync(new Uri("https://example.com/"));

        Assert.Equal(ProbeOutcome.Invalid, result.Outcome);
        Assert.Equal("target_not_public", result.ErrorCode);
        Assert.Equal(0, handler.CallCount);
    }

    [Fact]
    public async Task ProbeAsync_maps_transport_failure_without_exposing_exception_message()
    {
        using var handler = new StubHttpMessageHandler(_ => throw new HttpRequestException("private transport detail"));
        var service = CreateService(handler);

        var result = await service.ProbeAsync(new Uri("https://example.com/"));

        Assert.Equal(ProbeOutcome.Failed, result.Outcome);
        Assert.Equal("transport_error", result.ErrorCode);
        Assert.DoesNotContain("private transport detail", result.Message);
    }

    [Fact]
    public async Task ProbeAsync_maps_internal_cancellation_to_timeout()
    {
        using var handler = new StubHttpMessageHandler(_ => throw new OperationCanceledException());
        var service = CreateService(handler);

        var result = await service.ProbeAsync(new Uri("https://example.com/"));

        Assert.Equal(ProbeOutcome.Failed, result.Outcome);
        Assert.Equal("timeout", result.ErrorCode);
    }

    private static HttpProbeService CreateService(
        HttpMessageHandler handler,
        StubHostAddressResolver? resolver = null)
    {
        var client = new HttpClient(handler, disposeHandler: false)
        {
            Timeout = Timeout.InfiniteTimeSpan
        };

        return new HttpProbeService(
            new StubHttpClientFactory(client),
            resolver ?? new StubHostAddressResolver([IPAddress.Parse("93.184.216.34")]),
            Options.Create(new NetPulseOptions { ProbeTimeoutSeconds = 1 }),
            TimeProvider.System,
            NullLogger<HttpProbeService>.Instance);
    }
}
