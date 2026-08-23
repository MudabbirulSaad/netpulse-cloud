using System.Globalization;
using System.Net;
using NetPulse.Cloud.Core.Models;

namespace NetPulse.Cloud.Core.Validation;

public sealed class HostnameValidator : IHostnameValidator
{
    public const int MaximumHostnameLength = 253;

    public InputValidationResult<string> Validate(string? input)
    {
        var candidate = input?.Trim().TrimEnd('.').ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(candidate))
        {
            return InputValidationResult<string>.Failure("hostname_required", "Enter a hostname to resolve.");
        }

        if (candidate.Length > MaximumHostnameLength)
        {
            return InputValidationResult<string>.Failure("hostname_too_long", $"Hostnames must be {MaximumHostnameLength} characters or fewer.");
        }

        if (IPAddress.TryParse(candidate, out _))
        {
            return InputValidationResult<string>.Failure("hostname_required", "Enter a hostname rather than an IP address.");
        }

        string asciiHostname;
        try
        {
            asciiHostname = new IdnMapping().GetAscii(candidate);
        }
        catch (ArgumentException)
        {
            return InputValidationResult<string>.Failure("invalid_hostname", "Enter a valid DNS hostname such as example.com.");
        }

        if (asciiHostname.Length > MaximumHostnameLength ||
            Uri.CheckHostName(asciiHostname) != UriHostNameType.Dns ||
            asciiHostname.Split('.').Any(label =>
                label.Length is 0 or > 63 ||
                label.StartsWith('-') ||
                label.EndsWith('-') ||
                label.Any(character => !char.IsAsciiLetterOrDigit(character) && character != '-')))
        {
            return InputValidationResult<string>.Failure("invalid_hostname", "Enter a valid DNS hostname such as example.com.");
        }

        return InputValidationResult<string>.Success(asciiHostname);
    }
}
