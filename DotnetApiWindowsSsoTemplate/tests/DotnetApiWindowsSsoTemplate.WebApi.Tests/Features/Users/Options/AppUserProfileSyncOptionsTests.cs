using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Options;

namespace DotnetApiWindowsSsoTemplate.WebApi.Tests.Features.Users.Options;

public class AppUserProfileSyncOptionsTests
{
    [Theory]
    [InlineData(0, 1)]
    [InlineData(-10, 1)]
    [InlineData(30, 30)]
    public void GetSuccessTtl_Normalizes_Minutes(int ttlMinutes, int expectedMinutes)
    {
        var options = new AppUserProfileSyncOptions
        {
            TtlMinutes = ttlMinutes,
        };

        Assert.Equal(TimeSpan.FromMinutes(expectedMinutes), options.GetSuccessTtl());
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(-5, 1)]
    [InlineData(15, 15)]
    public void GetFailureTtl_Normalizes_Minutes(int ttlMinutes, int expectedMinutes)
    {
        var options = new AppUserProfileSyncOptions
        {
            FailureTtlMinutes = ttlMinutes,
        };

        Assert.Equal(TimeSpan.FromMinutes(expectedMinutes), options.GetFailureTtl());
    }
}
