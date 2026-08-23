using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NetPulse.Cloud.Core.Models;
using NetPulse.Cloud.Core.Services;

namespace NetPulse.Cloud.IntegrationTests;

public sealed class NetPulseApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("NetPulse:DeploymentLabel", "Integration Test");
        builder.UseSetting("NetPulse:BuildIdentifier", "integration-test");

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IHttpProbeService>();
            services.RemoveAll<IDnsProbeService>();
            services.AddSingleton<IHttpProbeService, FakeHttpProbeService>();
            services.AddSingleton<IDnsProbeService, FakeDnsProbeService>();
        });
    }

    private sealed class FakeHttpProbeService : IHttpProbeService
    {
        public Task<HttpProbeResult> ProbeAsync(Uri target, CancellationToken cancellationToken = default) =>
            Task.FromResult(new HttpProbeResult(
                target.AbsoluteUri,
                ProbeOutcome.Healthy,
                StatusCodes.Status204NoContent,
                12,
                DateTimeOffset.Parse("2026-08-23T01:02:03Z"),
                null,
                "The endpoint responded successfully."));
    }

    private sealed class FakeDnsProbeService : IDnsProbeService
    {
        public Task<DnsProbeResult> ResolveAsync(string hostname, CancellationToken cancellationToken = default) =>
            Task.FromResult(new DnsProbeResult(
                hostname,
                ProbeOutcome.Healthy,
                ["93.184.216.34"],
                4,
                DateTimeOffset.Parse("2026-08-23T01:02:03Z"),
                null,
                "The hostname resolved successfully."));
    }
}
