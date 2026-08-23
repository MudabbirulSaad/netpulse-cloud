using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Options;
using NetPulse.Cloud.Core.Configuration;

namespace NetPulse.Cloud.Web.Services;

public sealed class ApplicationMetadata(
    IOptions<NetPulseOptions> options,
    IHostEnvironment hostEnvironment)
{
    private static readonly Assembly ApplicationAssembly = typeof(ApplicationMetadata).Assembly;

    public string Name => "NetPulse Cloud";

    public string Version =>
        ApplicationAssembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion
            .Split('+', 2)[0] ?? "0.0.0";

    public string BuildIdentifier => options.Value.BuildIdentifier;

    public string DeploymentLabel => options.Value.DeploymentLabel;

    public int ProbeTimeoutSeconds => options.Value.ProbeTimeoutSeconds;

    public bool PhpNodeConfigured =>
        Uri.TryCreate(options.Value.PhpNodeBaseUrl, UriKind.Absolute, out _);

    public string EnvironmentName => hostEnvironment.EnvironmentName;

    public string Runtime => RuntimeInformation.FrameworkDescription;

    public string OperatingSystem => RuntimeInformation.OSDescription;

    public string Architecture => RuntimeInformation.ProcessArchitecture.ToString();
}
