using NetPulse.Cloud.Core.Configuration;
using NetPulse.Cloud.Infrastructure.Networking;

namespace NetPulse.Cloud.UnitTests.Configuration;

public sealed class NetPulseOptionsValidatorTests
{
    private readonly NetPulseOptionsValidator _validator = new();

    [Fact]
    public void Validate_accepts_safe_defaults()
    {
        var result = _validator.Validate(null, new NetPulseOptions());

        Assert.True(result.Succeeded);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(31)]
    public void Validate_rejects_timeout_outside_bounds(int timeoutSeconds)
    {
        var result = _validator.Validate(null, new NetPulseOptions { ProbeTimeoutSeconds = timeoutSeconds });

        Assert.True(result.Failed);
        Assert.Contains("ProbeTimeoutSeconds", result.FailureMessage);
    }

    [Theory]
    [InlineData("ftp://example.com")]
    [InlineData("relative/path")]
    [InlineData("https://user:password@example.com")]
    public void Validate_rejects_invalid_companion_url(string url)
    {
        var result = _validator.Validate(null, new NetPulseOptions { PhpNodeBaseUrl = url });

        Assert.True(result.Failed);
        Assert.Contains("PhpNodeBaseUrl", result.FailureMessage);
    }
}
