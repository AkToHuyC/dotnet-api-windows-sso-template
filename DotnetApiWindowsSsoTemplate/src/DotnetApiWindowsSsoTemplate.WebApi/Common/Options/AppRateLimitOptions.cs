namespace DotnetApiWindowsSsoTemplate.WebApi.Common.Options;

public sealed class AppRateLimitOptions
{
    public const string SectionName = "RateLimit";
    private const int DefaultPermitLimit = 60;
    private const int DefaultWindowSeconds = 60;
    private const int DefaultStrictPermitLimit = 10;
    private const int DefaultStrictWindowSeconds = 60;

    public bool Enabled { get; set; } = true;
    public int PermitLimit { get; set; } = DefaultPermitLimit;
    public int WindowSeconds { get; set; } = DefaultWindowSeconds;
    public int StrictPermitLimit { get; set; } = DefaultStrictPermitLimit;
    public int StrictWindowSeconds { get; set; } = DefaultStrictWindowSeconds;
    public string[] StrictPathPrefixes { get; set; } = ["/users/lookup", "/auth/register"];
    public string[] IgnoredPathPrefixes { get; set; } = ["/health", "/docs", "/openapi"];

    public int GetPermitLimit()
    {
        return PermitLimit > 0
            ? PermitLimit
            : DefaultPermitLimit;
    }

    public TimeSpan GetWindow()
    {
        return TimeSpan.FromSeconds(WindowSeconds > 0
            ? WindowSeconds
            : DefaultWindowSeconds);
    }

    public int GetStrictPermitLimit()
    {
        return StrictPermitLimit > 0
            ? StrictPermitLimit
            : DefaultStrictPermitLimit;
    }

    public TimeSpan GetStrictWindow()
    {
        return TimeSpan.FromSeconds(StrictWindowSeconds > 0
            ? StrictWindowSeconds
            : DefaultStrictWindowSeconds);
    }

    public string[] GetStrictPathPrefixes()
    {
        return NormalizePaths(StrictPathPrefixes);
    }

    public string[] GetIgnoredPathPrefixes()
    {
        return NormalizePaths(IgnoredPathPrefixes);
    }

    private static string[] NormalizePaths(IEnumerable<string>? values)
    {
        return values?
            .Select(value => value.Trim())
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Select(value => value.StartsWith('/') ? value : $"/{value}")
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray()
            ?? [];
    }
}
