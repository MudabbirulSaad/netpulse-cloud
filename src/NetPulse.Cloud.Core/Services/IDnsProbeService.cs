using NetPulse.Cloud.Core.Models;

namespace NetPulse.Cloud.Core.Services;

public interface IDnsProbeService
{
    Task<DnsProbeResult> ResolveAsync(
        string hostname,
        CancellationToken cancellationToken = default);
}
