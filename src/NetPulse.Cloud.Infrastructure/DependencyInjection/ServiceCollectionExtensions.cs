using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NetPulse.Cloud.Core.Configuration;
using NetPulse.Cloud.Core.Services;
using NetPulse.Cloud.Core.Validation;
using NetPulse.Cloud.Infrastructure.Networking;

namespace NetPulse.Cloud.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddNetPulseInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IHttpTargetValidator, HttpTargetValidator>();
        services.AddSingleton<IHostnameValidator, HostnameValidator>();
        services.AddSingleton<IHostAddressResolver, SystemHostAddressResolver>();
        services.AddSingleton<IValidateOptions<NetPulseOptions>, NetPulseOptionsValidator>();
        services.AddScoped<IHttpProbeService, HttpProbeService>();
        services.AddScoped<IDnsProbeService, DnsProbeService>();

        services
            .AddHttpClient(HttpProbeService.ClientName, client =>
            {
                client.Timeout = Timeout.InfiniteTimeSpan;
                client.DefaultRequestHeaders.UserAgent.ParseAdd("NetPulse-Cloud/1.0");
            })
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            {
                AllowAutoRedirect = false,
                AutomaticDecompression = DecompressionMethods.All,
                ConnectTimeout = TimeSpan.FromSeconds(NetPulseOptions.MaximumProbeTimeoutSeconds),
                ConnectCallback = SafeSocketConnector.ConnectAsync
            });

        return services;
    }
}
