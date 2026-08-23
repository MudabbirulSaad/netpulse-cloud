using System.Net;
using System.Net.Sockets;
using NetPulse.Cloud.Core.Validation;

namespace NetPulse.Cloud.Infrastructure.Networking;

public static class SafeSocketConnector
{
    public static async ValueTask<Stream> ConnectAsync(
        SocketsHttpConnectionContext context,
        CancellationToken cancellationToken)
    {
        var endpoint = context.DnsEndPoint;
        var addresses = await Dns.GetHostAddressesAsync(endpoint.Host, cancellationToken);

        if (addresses.Length == 0)
        {
            throw new SocketException((int)SocketError.HostNotFound);
        }

        if (addresses.Any(address => !NetworkAddressPolicy.IsPublic(address)))
        {
            throw new SocketException((int)SocketError.AccessDenied);
        }

        Exception? lastFailure = null;
        foreach (var address in addresses)
        {
            var socket = new Socket(address.AddressFamily, SocketType.Stream, ProtocolType.Tcp);

            try
            {
                await socket.ConnectAsync(
                    new IPEndPoint(address, endpoint.Port),
                    cancellationToken);

                return new NetworkStream(socket, ownsSocket: true);
            }
            catch (Exception exception) when (exception is SocketException or IOException)
            {
                socket.Dispose();
                lastFailure = exception;
            }
        }

        throw lastFailure ?? new SocketException((int)SocketError.HostUnreachable);
    }
}
