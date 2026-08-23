using System.Net;
using NetPulse.Cloud.Core.Models;

namespace NetPulse.Cloud.Core.Validation;

public sealed class HttpTargetValidator : IHttpTargetValidator
{
    public const int MaximumTargetLength = 2048;

    public InputValidationResult<Uri> Validate(string? input)
    {
        var candidate = input?.Trim();

        if (string.IsNullOrWhiteSpace(candidate))
        {
            return InputValidationResult<Uri>.Failure("target_required", "Enter an HTTP or HTTPS target.");
        }

        if (candidate.Length > MaximumTargetLength)
        {
            return InputValidationResult<Uri>.Failure("target_too_long", $"Targets must be {MaximumTargetLength} characters or fewer.");
        }

        if (!Uri.TryCreate(candidate, UriKind.Absolute, out var uri) || string.IsNullOrWhiteSpace(uri.Host))
        {
            return InputValidationResult<Uri>.Failure("invalid_url", "Enter a complete URL such as https://example.com.");
        }

        if (!string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
        {
            return InputValidationResult<Uri>.Failure("unsupported_scheme", "Only HTTP and HTTPS targets are supported.");
        }

        if (!string.IsNullOrEmpty(uri.UserInfo))
        {
            return InputValidationResult<Uri>.Failure("credentials_not_allowed", "Targets cannot include embedded credentials.");
        }

        if (string.Equals(uri.Host, "localhost", StringComparison.OrdinalIgnoreCase) ||
            uri.Host.EndsWith(".localhost", StringComparison.OrdinalIgnoreCase) ||
            uri.Host.EndsWith(".local", StringComparison.OrdinalIgnoreCase))
        {
            return InputValidationResult<Uri>.Failure("target_not_public", "Local network targets are not allowed.");
        }

        if (IPAddress.TryParse(uri.IdnHost, out var address) && !NetworkAddressPolicy.IsPublic(address))
        {
            return InputValidationResult<Uri>.Failure("target_not_public", "Private, loopback, and link-local targets are not allowed.");
        }

        var normalized = new UriBuilder(uri)
        {
            Fragment = string.Empty,
            Host = uri.IdnHost.ToLowerInvariant()
        }.Uri;

        return InputValidationResult<Uri>.Success(normalized);
    }
}
