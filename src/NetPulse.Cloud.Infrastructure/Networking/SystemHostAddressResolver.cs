using System.Net;
using NetPulse.Cloud.Core.Services;

namespace NetPulse.Cloud.Infrastructure.Networking;

public sealed class SystemHostAddressResolver : IHostAddressResolver
{
    public async Task<IReadOnlyList<IPAddress>> ResolveAsync(
        string hostname,
        CancellationToken cancellationToken = default)
    {
        var addresses = await Dns.GetHostAddressesAsync(hostname, cancellationToken);
        return addresses.Distinct().ToArray();
    }
}
