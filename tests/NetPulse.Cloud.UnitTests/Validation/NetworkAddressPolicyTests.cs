using System.Net;
using NetPulse.Cloud.Core.Validation;

namespace NetPulse.Cloud.UnitTests.Validation;

public sealed class NetworkAddressPolicyTests
{
    [Theory]
    [InlineData("0.0.0.0")]
    [InlineData("10.0.0.1")]
    [InlineData("100.64.0.1")]
    [InlineData("127.0.0.1")]
    [InlineData("169.254.1.1")]
    [InlineData("172.16.0.1")]
    [InlineData("192.168.1.1")]
    [InlineData("198.51.100.1")]
    [InlineData("203.0.113.1")]
    [InlineData("224.0.0.1")]
    [InlineData("::1")]
    [InlineData("fc00::1")]
    [InlineData("fe80::1")]
    [InlineData("2001:db8::1")]
    public void IsPublic_rejects_non_public_ranges(string input)
    {
        Assert.False(NetworkAddressPolicy.IsPublic(IPAddress.Parse(input)));
    }

    [Theory]
    [InlineData("1.1.1.1")]
    [InlineData("8.8.8.8")]
    [InlineData("93.184.216.34")]
    [InlineData("2606:4700:4700::1111")]
    public void IsPublic_accepts_public_addresses(string input)
    {
        Assert.True(NetworkAddressPolicy.IsPublic(IPAddress.Parse(input)));
    }
}
