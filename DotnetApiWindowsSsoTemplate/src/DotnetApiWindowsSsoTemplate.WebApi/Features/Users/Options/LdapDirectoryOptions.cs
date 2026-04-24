namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Options;

public sealed class LdapDirectoryOptions
{
    public const string SectionName = "LdapDirectory";
    private const int DefaultClientTimeoutSeconds = 5;
    private const int DefaultServerTimeLimitSeconds = 5;
    private const int DefaultLookupPageSize = 100;
    private const int DefaultLookupSizeLimit = 100;

    public List<string> SearchBaseDns { get; set; } = [];
    public int ClientTimeoutSeconds { get; set; } = DefaultClientTimeoutSeconds;
    public int ServerTimeLimitSeconds { get; set; } = DefaultServerTimeLimitSeconds;
    public int LookupPageSize { get; set; } = DefaultLookupPageSize;
    public int LookupSizeLimit { get; set; } = DefaultLookupSizeLimit;

    public IReadOnlyList<string> GetSearchPaths()
    {
        return SearchBaseDns
            .Where(static baseDn => !string.IsNullOrWhiteSpace(baseDn))
            .Select(static baseDn => baseDn.Trim())
            .Select(static baseDn => baseDn.StartsWith("LDAP://", StringComparison.OrdinalIgnoreCase)
                ? baseDn
                : $"LDAP://{baseDn}")
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public TimeSpan GetClientTimeout()
    {
        return TimeSpan.FromSeconds(ClientTimeoutSeconds > 0
            ? ClientTimeoutSeconds
            : DefaultClientTimeoutSeconds);
    }

    public TimeSpan GetServerTimeLimit()
    {
        return TimeSpan.FromSeconds(ServerTimeLimitSeconds > 0
            ? ServerTimeLimitSeconds
            : DefaultServerTimeLimitSeconds);
    }

    public int GetLookupPageSize()
    {
        return LookupPageSize > 0
            ? LookupPageSize
            : DefaultLookupPageSize;
    }

    public int GetLookupSizeLimit()
    {
        return LookupSizeLimit > 0
            ? LookupSizeLimit
            : DefaultLookupSizeLimit;
    }
}
