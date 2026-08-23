namespace NetPulse.Cloud.Core.Models;

public sealed record HttpProbeResult(
    string Target,
    ProbeOutcome Outcome,
    int? StatusCode,
    long ElapsedMs,
    DateTimeOffset CheckedAtUtc,
    string? ErrorCode,
    string Message);
