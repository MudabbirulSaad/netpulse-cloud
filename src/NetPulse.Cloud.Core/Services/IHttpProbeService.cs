using NetPulse.Cloud.Core.Models;

namespace NetPulse.Cloud.Core.Services;

public interface IHttpProbeService
{
    Task<HttpProbeResult> ProbeAsync(
        Uri target,
        CancellationToken cancellationToken = default);
}
