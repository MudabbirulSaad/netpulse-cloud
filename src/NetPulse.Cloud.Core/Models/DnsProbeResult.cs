namespace NetPulse.Cloud.Core.Models;

public sealed record DnsProbeResult(
    string Hostname,
    ProbeOutcome Outcome,
    IReadOnlyList<string> Addresses,
    long ElapsedMs,
    DateTimeOffset CheckedAtUtc,
    string? ErrorCode,
    string Message);
