using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Options;

namespace DotnetApiWindowsSsoTemplate.WebApi.Tests.Features.Users.Options;

public class LdapDirectoryOptionsTests
{
    [Fact]
    public void GetSearchPaths_Normalizes_And_Deduplicates_BaseDns()
    {
        var options = new LdapDirectoryOptions
        {
            SearchBaseDns =
            [
                " OU=Users,DC=company,DC=local ",
                "LDAP://OU=Users,DC=company,DC=local",
                "",
                "OU=Service Accounts,DC=company,DC=local"
            ]
        };

        var paths = options.GetSearchPaths();

        Assert.Equal(
            [
                "LDAP://OU=Users,DC=company,DC=local",
                "LDAP://OU=Service Accounts,DC=company,DC=local"
            ],
            paths);
    }

    [Theory]
    [InlineData(0, 5)]
    [InlineData(-10, 5)]
    [InlineData(12, 12)]
    public void GetClientTimeout_Normalizes_Seconds(int timeoutSeconds, int expectedSeconds)
    {
        var options = new LdapDirectoryOptions
        {
            ClientTimeoutSeconds = timeoutSeconds
        };

        Assert.Equal(TimeSpan.FromSeconds(expectedSeconds), options.GetClientTimeout());
    }

    [Theory]
    [InlineData(0, 5)]
    [InlineData(-10, 5)]
    [InlineData(7, 7)]
    public void GetServerTimeLimit_Normalizes_Seconds(int timeoutSeconds, int expectedSeconds)
    {
        var options = new LdapDirectoryOptions
        {
            ServerTimeLimitSeconds = timeoutSeconds
        };

        Assert.Equal(TimeSpan.FromSeconds(expectedSeconds), options.GetServerTimeLimit());
    }

    [Theory]
    [InlineData(0, 100)]
    [InlineData(-10, 100)]
    [InlineData(250, 250)]
    public void GetLookupPageSize_Normalizes_Value(int pageSize, int expected)
    {
        var options = new LdapDirectoryOptions
        {
            LookupPageSize = pageSize
        };

        Assert.Equal(expected, options.GetLookupPageSize());
    }

    [Theory]
    [InlineData(0, 100)]
    [InlineData(-10, 100)]
    [InlineData(250, 250)]
    public void GetLookupSizeLimit_Normalizes_Value(int sizeLimit, int expected)
    {
        var options = new LdapDirectoryOptions
        {
            LookupSizeLimit = sizeLimit
        };

        Assert.Equal(expected, options.GetLookupSizeLimit());
    }
}
