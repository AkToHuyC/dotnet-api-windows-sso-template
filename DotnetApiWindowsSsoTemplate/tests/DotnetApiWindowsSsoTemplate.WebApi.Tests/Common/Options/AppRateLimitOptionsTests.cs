using DotnetApiWindowsSsoTemplate.WebApi.Common.Options;

namespace DotnetApiWindowsSsoTemplate.WebApi.Tests.Common.Options;

public class AppRateLimitOptionsTests
{
    [Theory]
    [InlineData(0, 60)]
    [InlineData(-1, 60)]
    [InlineData(25, 25)]
    public void GetPermitLimit_Normalizes_Value(int permitLimit, int expected)
    {
        var options = new AppRateLimitOptions
        {
            PermitLimit = permitLimit
        };

        Assert.Equal(expected, options.GetPermitLimit());
    }

    [Theory]
    [InlineData(0, 60)]
    [InlineData(-1, 60)]
    [InlineData(15, 15)]
    public void GetWindow_Normalizes_Value(int seconds, int expected)
    {
        var options = new AppRateLimitOptions
        {
            WindowSeconds = seconds
        };

        Assert.Equal(TimeSpan.FromSeconds(expected), options.GetWindow());
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(-1, 10)]
    [InlineData(5, 5)]
    public void GetStrictPermitLimit_Normalizes_Value(int permitLimit, int expected)
    {
        var options = new AppRateLimitOptions
        {
            StrictPermitLimit = permitLimit
        };

        Assert.Equal(expected, options.GetStrictPermitLimit());
    }

    [Theory]
    [InlineData(0, 60)]
    [InlineData(-1, 60)]
    [InlineData(15, 15)]
    public void GetStrictWindow_Normalizes_Value(int seconds, int expected)
    {
        var options = new AppRateLimitOptions
        {
            StrictWindowSeconds = seconds
        };

        Assert.Equal(TimeSpan.FromSeconds(expected), options.GetStrictWindow());
    }

    [Fact]
    public void GetStrictPathPrefixes_Normalizes_Paths()
    {
        var options = new AppRateLimitOptions
        {
            StrictPathPrefixes = [" users/lookup ", "/auth/register", "/auth/register"]
        };

        Assert.Equal(
            ["/users/lookup", "/auth/register"],
            options.GetStrictPathPrefixes());
    }

    [Fact]
    public void GetIgnoredPathPrefixes_Normalizes_Paths()
    {
        var options = new AppRateLimitOptions
        {
            IgnoredPathPrefixes = [" health ", "/docs", "/docs"]
        };

        Assert.Equal(
            ["/health", "/docs"],
            options.GetIgnoredPathPrefixes());
    }
}
