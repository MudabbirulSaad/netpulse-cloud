using System.Diagnostics;
using System.Net.Sockets;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NetPulse.Cloud.Core.Configuration;
using NetPulse.Cloud.Core.Models;
using NetPulse.Cloud.Core.Services;
using NetPulse.Cloud.Core.Validation;

namespace NetPulse.Cloud.Infrastructure.Networking;

public sealed class HttpProbeService(
    IHttpClientFactory httpClientFactory,
    IHostAddressResolver addressResolver,
    IOptions<NetPulseOptions> options,
    TimeProvider timeProvider,
    ILogger<HttpProbeService> logger) : IHttpProbeService
{
    public const string ClientName = "NetPulseProbe";

    public async Task<HttpProbeResult> ProbeAsync(
        Uri target,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(target);

        var startedAt = Stopwatch.GetTimestamp();
        var checkedAtUtc = timeProvider.GetUtcNow();
        var safeLogTarget = target.GetLeftPart(UriPartial.Authority);
        var timeout = TimeSpan.FromSeconds(options.Value.ProbeTimeoutSeconds);

        logger.LogInformation(
            NetPulseLogEvents.HttpProbeStarted,
            "NetPulse.HttpProbe.Started ProbeType {ProbeType} Target {Target}",
            "HTTP",
            safeLogTarget);

        using var timeoutSource = new CancellationTokenSource(timeout, timeProvider);
        using var linkedSource = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken,
            timeoutSource.Token);

        try
        {
            var addresses = await addressResolver.ResolveAsync(target.IdnHost, linkedSource.Token);
            if (addresses.Count == 0)
            {
                return Failure("dns_no_addresses", "The target hostname returned no addresses.");
            }

            if (addresses.Any(address => !NetworkAddressPolicy.IsPublic(address)))
            {
                var invalidResult = new HttpProbeResult(
                    target.AbsoluteUri,
                    ProbeOutcome.Invalid,
                    null,
                    ElapsedMilliseconds(startedAt),
                    checkedAtUtc,
                    "target_not_public",
                    "The target resolves to a non-public network address.");

                LogFailure(invalidResult);
                return invalidResult;
            }

            using var request = new HttpRequestMessage(HttpMethod.Get, target);
            using var response = await httpClientFactory
                .CreateClient(ClientName)
                .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, linkedSource.Token);

            var statusCode = (int)response.StatusCode;
            var result = new HttpProbeResult(
                target.AbsoluteUri,
                response.IsSuccessStatusCode ? ProbeOutcome.Healthy : ProbeOutcome.Degraded,
                statusCode,
                ElapsedMilliseconds(startedAt),
                checkedAtUtc,
                null,
                $"Target responded with HTTP {statusCode}.");

            logger.LogInformation(
                NetPulseLogEvents.HttpProbeCompleted,
                "NetPulse.HttpProbe.Completed ProbeType {ProbeType} Target {Target} ElapsedMs {ElapsedMs} Outcome {Outcome} StatusCode {StatusCode}",
                "HTTP",
                safeLogTarget,
                result.ElapsedMs,
                result.Outcome,
                result.StatusCode);

            return result;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Failure("timeout", $"The target did not respond within {timeout.TotalSeconds:0} seconds.");
        }
        catch (SocketException exception)
        {
            return Failure("dns_resolution_failed", "The target hostname could not be resolved.", exception);
        }
        catch (HttpRequestException exception)
        {
            return Failure("transport_error", "The target could not be reached.", exception);
        }

        HttpProbeResult Failure(string errorCode, string message, Exception? exception = null)
        {
            var result = new HttpProbeResult(
                target.AbsoluteUri,
                ProbeOutcome.Failed,
                null,
                ElapsedMilliseconds(startedAt),
                checkedAtUtc,
                errorCode,
                message);

            LogFailure(result, exception);
            return result;
        }

        void LogFailure(HttpProbeResult result, Exception? exception = null)
        {
            logger.LogWarning(
                NetPulseLogEvents.HttpProbeFailed,
                exception,
                "NetPulse.HttpProbe.Failed ProbeType {ProbeType} Target {Target} ElapsedMs {ElapsedMs} Outcome {Outcome} ErrorCode {ErrorCode}",
                "HTTP",
                safeLogTarget,
                result.ElapsedMs,
                result.Outcome,
                result.ErrorCode);
        }
    }

    private static long ElapsedMilliseconds(long startedAt) =>
        (long)Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds;
}
