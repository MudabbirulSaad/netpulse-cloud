using Microsoft.Extensions.Options;
using NetPulse.Cloud.Core.Configuration;

namespace NetPulse.Cloud.Infrastructure.Networking;

public sealed class NetPulseOptionsValidator : IValidateOptions<NetPulseOptions>
{
    public ValidateOptionsResult Validate(string? name, NetPulseOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.DeploymentLabel) || options.DeploymentLabel.Length > 40)
        {
            return ValidateOptionsResult.Fail("NetPulse:DeploymentLabel must contain between 1 and 40 characters.");
        }

        if (options.DeploymentLabel.Any(char.IsControl))
        {
            return ValidateOptionsResult.Fail("NetPulse:DeploymentLabel cannot contain control characters.");
        }

        if (options.ProbeTimeoutSeconds is < NetPulseOptions.MinimumProbeTimeoutSeconds or > NetPulseOptions.MaximumProbeTimeoutSeconds)
        {
            return ValidateOptionsResult.Fail(
                $"NetPulse:ProbeTimeoutSeconds must be between {NetPulseOptions.MinimumProbeTimeoutSeconds} and {NetPulseOptions.MaximumProbeTimeoutSeconds}.");
        }

        if (string.IsNullOrWhiteSpace(options.BuildIdentifier) ||
            options.BuildIdentifier.Length > 64 ||
            options.BuildIdentifier.Any(char.IsControl))
        {
            return ValidateOptionsResult.Fail("NetPulse:BuildIdentifier must contain between 1 and 64 printable characters.");
        }

        if (!string.IsNullOrWhiteSpace(options.PhpNodeBaseUrl))
        {
            if (!Uri.TryCreate(options.PhpNodeBaseUrl, UriKind.Absolute, out var uri) ||
                (!string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) &&
                 !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)) ||
                !string.IsNullOrEmpty(uri.UserInfo))
            {
                return ValidateOptionsResult.Fail("NetPulse:PhpNodeBaseUrl must be an HTTP or HTTPS URL without embedded credentials.");
            }
        }

        return ValidateOptionsResult.Success;
    }
}
