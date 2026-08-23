using System.Net;

namespace NetPulse.Cloud.Core.Services;

public interface IHostAddressResolver
{
    Task<IReadOnlyList<IPAddress>> ResolveAsync(
        string hostname,
        CancellationToken cancellationToken = default);
}
