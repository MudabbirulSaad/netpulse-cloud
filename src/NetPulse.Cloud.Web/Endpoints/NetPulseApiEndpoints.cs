using NetPulse.Cloud.Core.Services;
using NetPulse.Cloud.Core.Validation;
using NetPulse.Cloud.Web.Services;

namespace NetPulse.Cloud.Web.Endpoints;

public static class NetPulseApiEndpoints
{
    private static readonly EventId ValidationRejected = new(1201, "NetPulse.Validation.Rejected");

    public static IEndpointRouteBuilder MapNetPulseApi(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1");

        group.MapGet("/status", (ApplicationMetadata metadata, TimeProvider timeProvider) => Results.Ok(new
        {
            name = metadata.Name,
            status = "Operational",
            version = metadata.Version,
            deployment = metadata.DeploymentLabel,
            timestampUtc = timeProvider.GetUtcNow()
        }));

        group.MapGet("/version", (ApplicationMetadata metadata) => Results.Ok(new
        {
            version = metadata.Version,
            build = metadata.BuildIdentifier
        }));

        group.MapGet("/config/public", (ApplicationMetadata metadata) => Results.Ok(new
        {
            deploymentLabel = metadata.DeploymentLabel,
            probeTimeoutSeconds = metadata.ProbeTimeoutSeconds,
            phpNodeConfigured = metadata.PhpNodeConfigured,
            environment = metadata.EnvironmentName
        }));

        group.MapPost("/probes/http", RunHttpProbeAsync);
        group.MapPost("/probes/dns", RunDnsProbeAsync);

        return endpoints;
    }

    private static async Task<IResult> RunHttpProbeAsync(
        HttpProbeRequest request,
        IHttpTargetValidator validator,
        IHttpProbeService probeService,
        ILoggerFactory loggerFactory,
        HttpContext context)
    {
        var validation = validator.Validate(request.Target);
        if (!validation.IsValid)
        {
            LogValidationRejection(
                loggerFactory,
                context,
                "HTTP",
                validation.ErrorCode,
                request.Target?.Length ?? 0);

            return ValidationProblem("target", validation.ErrorCode!, validation.Message!);
        }

        var result = await probeService.ProbeAsync(validation.Value!, context.RequestAborted);
        return Results.Ok(result);
    }

    private static async Task<IResult> RunDnsProbeAsync(
        DnsProbeRequest request,
        IHostnameValidator validator,
        IDnsProbeService probeService,
        ILoggerFactory loggerFactory,
        HttpContext context)
    {
        var validation = validator.Validate(request.Hostname);
        if (!validation.IsValid)
        {
            LogValidationRejection(
                loggerFactory,
                context,
                "DNS",
                validation.ErrorCode,
                request.Hostname?.Length ?? 0);

            return ValidationProblem("hostname", validation.ErrorCode!, validation.Message!);
        }

        var result = await probeService.ResolveAsync(validation.Value!, context.RequestAborted);
        return Results.Ok(result);
    }

    private static IResult ValidationProblem(string field, string errorCode, string message) =>
        Results.ValidationProblem(
            new Dictionary<string, string[]> { [field] = [message] },
            title: "Probe validation failed",
            statusCode: StatusCodes.Status400BadRequest,
            extensions: new Dictionary<string, object?> { ["errorCode"] = errorCode });

    private static void LogValidationRejection(
        ILoggerFactory loggerFactory,
        HttpContext context,
        string probeType,
        string? errorCode,
        int inputLength)
    {
        loggerFactory.CreateLogger("NetPulse.Validation").LogWarning(
            ValidationRejected,
            "NetPulse.Validation.Rejected ProbeType {ProbeType} ErrorCode {ErrorCode} InputLength {InputLength} RequestId {RequestId}",
            probeType,
            errorCode,
            inputLength,
            context.TraceIdentifier);
    }
}

public sealed record HttpProbeRequest(string? Target);

public sealed record DnsProbeRequest(string? Hostname);
