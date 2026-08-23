using System.Diagnostics;
using System.Net.Sockets;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NetPulse.Cloud.Core.Configuration;
using NetPulse.Cloud.Core.Models;
using NetPulse.Cloud.Core.Services;
using NetPulse.Cloud.Core.Validation;

namespace NetPulse.Cloud.Infrastructure.Networking;

public sealed class DnsProbeService(
    IHostAddressResolver addressResolver,
    IOptions<NetPulseOptions> options,
    TimeProvider timeProvider,
    ILogger<DnsProbeService> logger) : IDnsProbeService
{
    private const int MaximumReturnedAddresses = 8;

    public async Task<DnsProbeResult> ResolveAsync(
        string hostname,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(hostname);

        var startedAt = Stopwatch.GetTimestamp();
        var checkedAtUtc = timeProvider.GetUtcNow();
        var timeout = TimeSpan.FromSeconds(options.Value.ProbeTimeoutSeconds);

        logger.LogInformation(
            NetPulseLogEvents.DnsProbeStarted,
            "NetPulse.DnsProbe.Started ProbeType {ProbeType} Target {Target}",
            "DNS",
            hostname);

        using var timeoutSource = new CancellationTokenSource(timeout, timeProvider);
        using var linkedSource = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken,
            timeoutSource.Token);

        try
        {
            var resolvedAddresses = (await addressResolver.ResolveAsync(hostname, linkedSource.Token))
                .Distinct()
                .ToArray();

            if (resolvedAddresses.Length == 0)
            {
                return Failure("dns_no_addresses", "The hostname returned no addresses.");
            }

            if (resolvedAddresses.Any(address => !NetworkAddressPolicy.IsPublic(address)))
            {
                return Invalid("target_not_public", "The hostname resolves to a non-public network address.");
            }

            var addresses = resolvedAddresses
                .OrderBy(address => address.AddressFamily)
                .ThenBy(address => address.ToString(), StringComparer.Ordinal)
                .Take(MaximumReturnedAddresses)
                .Select(address => address.ToString())
                .ToArray();

            var result = new DnsProbeResult(
                hostname,
                ProbeOutcome.Healthy,
                addresses,
                ElapsedMilliseconds(startedAt),
                checkedAtUtc,
                null,
                $"Resolved {addresses.Length} address{(addresses.Length == 1 ? string.Empty : "es")}.");

            logger.LogInformation(
                NetPulseLogEvents.DnsProbeCompleted,
                "NetPulse.DnsProbe.Completed ProbeType {ProbeType} Target {Target} ElapsedMs {ElapsedMs} Outcome {Outcome} AddressCount {AddressCount}",
                "DNS",
                hostname,
                result.ElapsedMs,
                result.Outcome,
                result.Addresses.Count);

            return result;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Failure("timeout", $"DNS resolution did not complete within {timeout.TotalSeconds:0} seconds.");
        }
        catch (SocketException exception)
        {
            return Failure("dns_resolution_failed", "The hostname could not be resolved.", exception);
        }

        DnsProbeResult Failure(string errorCode, string message, Exception? exception = null)
        {
            var result = new DnsProbeResult(
                hostname,
                ProbeOutcome.Failed,
                [],
                ElapsedMilliseconds(startedAt),
                checkedAtUtc,
                errorCode,
                message);

            logger.LogWarning(
                NetPulseLogEvents.DnsProbeFailed,
                exception,
                "NetPulse.DnsProbe.Failed ProbeType {ProbeType} Target {Target} ElapsedMs {ElapsedMs} Outcome {Outcome} ErrorCode {ErrorCode}",
                "DNS",
                hostname,
                result.ElapsedMs,
                result.Outcome,
                result.ErrorCode);

            return result;
        }

        DnsProbeResult Invalid(string errorCode, string message)
        {
            var result = new DnsProbeResult(
                hostname,
                ProbeOutcome.Invalid,
                [],
                ElapsedMilliseconds(startedAt),
                checkedAtUtc,
                errorCode,
                message);

            logger.LogWarning(
                NetPulseLogEvents.DnsProbeFailed,
                "NetPulse.DnsProbe.Failed ProbeType {ProbeType} Target {Target} ElapsedMs {ElapsedMs} Outcome {Outcome} ErrorCode {ErrorCode}",
                "DNS",
                hostname,
                result.ElapsedMs,
                result.Outcome,
                result.ErrorCode);

            return result;
        }
    }

    private static long ElapsedMilliseconds(long startedAt) =>
        (long)Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds;
}
