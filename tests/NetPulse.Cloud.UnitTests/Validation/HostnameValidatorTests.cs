using NetPulse.Cloud.Core.Validation;

namespace NetPulse.Cloud.UnitTests.Validation;

public sealed class HostnameValidatorTests
{
    private readonly HostnameValidator _validator = new();

    [Theory]
    [InlineData(null, "hostname_required")]
    [InlineData("", "hostname_required")]
    [InlineData("192.0.2.1", "hostname_required")]
    [InlineData("bad_host.example", "invalid_hostname")]
    [InlineData("-bad.example", "invalid_hostname")]
    [InlineData("bad-.example", "invalid_hostname")]
    public void Validate_rejects_invalid_hostnames(string? input, string expectedErrorCode)
    {
        var result = _validator.Validate(input);

        Assert.False(result.IsValid);
        Assert.Equal(expectedErrorCode, result.ErrorCode);
    }

    [Fact]
    public void Validate_normalizes_case_and_trailing_dot()
    {
        var result = _validator.Validate("  WWW.Example.COM.  ");

        Assert.True(result.IsValid);
        Assert.Equal("www.example.com", result.Value);
    }

    [Fact]
    public void Validate_converts_international_hostname_to_ascii()
    {
        var result = _validator.Validate("münich.example");

        Assert.True(result.IsValid);
        Assert.Equal("xn--mnich-kva.example", result.Value);
    }

    [Fact]
    public void Validate_rejects_oversized_hostname()
    {
        var result = _validator.Validate($"{new string('a', 63)}.{new string('b', 63)}.{new string('c', 63)}.{new string('d', 63)}");

        Assert.False(result.IsValid);
        Assert.Equal("hostname_too_long", result.ErrorCode);
    }
}
