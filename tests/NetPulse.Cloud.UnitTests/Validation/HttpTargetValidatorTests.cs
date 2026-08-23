using NetPulse.Cloud.Core.Validation;

namespace NetPulse.Cloud.UnitTests.Validation;

public sealed class HttpTargetValidatorTests
{
    private readonly HttpTargetValidator _validator = new();

    [Theory]
    [InlineData(null, "target_required")]
    [InlineData("", "target_required")]
    [InlineData("example.com", "invalid_url")]
    [InlineData("ftp://example.com", "unsupported_scheme")]
    [InlineData("https://user:password@example.com", "credentials_not_allowed")]
    [InlineData("http://localhost", "target_not_public")]
    [InlineData("http://service.local", "target_not_public")]
    [InlineData("http://127.0.0.1", "target_not_public")]
    [InlineData("http://10.1.2.3", "target_not_public")]
    public void Validate_rejects_unsafe_or_malformed_targets(string? input, string expectedErrorCode)
    {
        var result = _validator.Validate(input);

        Assert.False(result.IsValid);
        Assert.Equal(expectedErrorCode, result.ErrorCode);
        Assert.Null(result.Value);
    }

    [Fact]
    public void Validate_normalizes_host_and_removes_fragment()
    {
        var result = _validator.Validate("  HTTPS://EXAMPLE.COM:443/path?q=1#fragment  ");

        Assert.True(result.IsValid);
        Assert.Equal("https://example.com/path?q=1", result.Value!.AbsoluteUri);
    }

    [Fact]
    public void Validate_rejects_oversized_targets()
    {
        var result = _validator.Validate($"https://example.com/{new string('a', HttpTargetValidator.MaximumTargetLength)}");

        Assert.False(result.IsValid);
        Assert.Equal("target_too_long", result.ErrorCode);
    }
}
