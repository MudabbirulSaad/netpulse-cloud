using System.Net;
using System.Net.Sockets;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NetPulse.Cloud.Core.Configuration;
using NetPulse.Cloud.Core.Models;
using NetPulse.Cloud.Infrastructure.Networking;
using NetPulse.Cloud.UnitTests.Support;

namespace NetPulse.Cloud.UnitTests.Networking;

public sealed class DnsProbeServiceTests
{
    [Fact]
    public async Task ResolveAsync_returns_distinct_sorted_addresses()
    {
        var resolver = new StubHostAddressResolver(
            [IPAddress.Parse("2001:4860:4860::8888"), IPAddress.Parse("8.8.8.8"), IPAddress.Parse("8.8.8.8")]);
        var service = CreateService(resolver);

        var result = await service.ResolveAsync("example.com");

        Assert.Equal(ProbeOutcome.Healthy, result.Outcome);
        Assert.Equal(["8.8.8.8", "2001:4860:4860::8888"], result.Addresses);
        Assert.Null(result.ErrorCode);
    }

    [Fact]
    public async Task ResolveAsync_maps_empty_result_to_failure()
    {
        var service = CreateService(new StubHostAddressResolver([]));

        var result = await service.ResolveAsync("example.com");

        Assert.Equal(ProbeOutcome.Failed, result.Outcome);
        Assert.Equal("dns_no_addresses", result.ErrorCode);
    }

    [Fact]
    public async Task ResolveAsync_rejects_result_containing_non_public_address()
    {
        var service = CreateService(new StubHostAddressResolver(
            [IPAddress.Parse("93.184.216.34"), IPAddress.Parse("10.0.0.8")]));

        var result = await service.ResolveAsync("example.com");

        Assert.Equal(ProbeOutcome.Invalid, result.Outcome);
        Assert.Equal("target_not_public", result.ErrorCode);
        Assert.Empty(result.Addresses);
    }

    [Fact]
    public async Task ResolveAsync_maps_socket_failure()
    {
        var service = CreateService(new StubHostAddressResolver(_ => throw new SocketException()));

        var result = await service.ResolveAsync("missing.example");

        Assert.Equal(ProbeOutcome.Failed, result.Outcome);
        Assert.Equal("dns_resolution_failed", result.ErrorCode);
    }

    [Fact]
    public async Task ResolveAsync_maps_internal_cancellation_to_timeout()
    {
        var service = CreateService(new StubHostAddressResolver(_ => throw new OperationCanceledException()));

        var result = await service.ResolveAsync("slow.example");

        Assert.Equal(ProbeOutcome.Failed, result.Outcome);
        Assert.Equal("timeout", result.ErrorCode);
    }

    [Fact]
    public async Task ResolveAsync_propagates_caller_cancellation()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var service = CreateService(new StubHostAddressResolver(token => throw new OperationCanceledException(token)));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => service.ResolveAsync("cancelled.example", cancellation.Token));
    }

    private static DnsProbeService CreateService(StubHostAddressResolver resolver) =>
        new(
            resolver,
            Options.Create(new NetPulseOptions { ProbeTimeoutSeconds = 1 }),
            TimeProvider.System,
            NullLogger<DnsProbeService>.Instance);
}
