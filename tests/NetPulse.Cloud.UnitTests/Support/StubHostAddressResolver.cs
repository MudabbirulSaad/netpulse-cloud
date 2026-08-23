using System.Net;
using NetPulse.Cloud.Core.Services;

namespace NetPulse.Cloud.UnitTests.Support;

internal sealed class StubHostAddressResolver : IHostAddressResolver
{
    private readonly Func<CancellationToken, IReadOnlyList<IPAddress>> _resolve;

    public StubHostAddressResolver(IReadOnlyList<IPAddress> addresses)
        : this(_ => addresses)
    {
    }

    public StubHostAddressResolver(Func<CancellationToken, IReadOnlyList<IPAddress>> resolve)
    {
        _resolve = resolve;
    }

    public Task<IReadOnlyList<IPAddress>> ResolveAsync(
        string hostname,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(_resolve(cancellationToken));
}
