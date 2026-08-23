using Microsoft.Extensions.Logging;

namespace NetPulse.Cloud.Infrastructure.Networking;

public static class NetPulseLogEvents
{
    public static readonly EventId HttpProbeStarted = new(2001, "NetPulse.HttpProbe.Started");
    public static readonly EventId HttpProbeCompleted = new(2002, "NetPulse.HttpProbe.Completed");
    public static readonly EventId HttpProbeFailed = new(2003, "NetPulse.HttpProbe.Failed");
    public static readonly EventId DnsProbeStarted = new(2101, "NetPulse.DnsProbe.Started");
    public static readonly EventId DnsProbeCompleted = new(2102, "NetPulse.DnsProbe.Completed");
    public static readonly EventId DnsProbeFailed = new(2103, "NetPulse.DnsProbe.Failed");
}
