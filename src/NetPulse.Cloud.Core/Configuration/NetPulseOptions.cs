namespace NetPulse.Cloud.Core.Configuration;

public sealed class NetPulseOptions
{
    public const string SectionName = "NetPulse";
    public const int MinimumProbeTimeoutSeconds = 1;
    public const int MaximumProbeTimeoutSeconds = 30;

    public string DeploymentLabel { get; set; } = "Local";

    public int ProbeTimeoutSeconds { get; set; } = 8;

    public string BuildIdentifier { get; set; } = "local";

    public string? PhpNodeBaseUrl { get; set; }
}
