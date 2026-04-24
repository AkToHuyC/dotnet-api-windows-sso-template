namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Options;

public sealed class AppUserProfileSyncOptions
{
    public const string SectionName = "AppUserProfileSync";

    public bool Enabled { get; set; } = true;
    public int TtlMinutes { get; set; } = 720;
    public int FailureTtlMinutes { get; set; } = 15;

    public TimeSpan GetSuccessTtl()
    {
        return NormalizeMinutes(TtlMinutes);
    }

    public TimeSpan GetFailureTtl()
    {
        return NormalizeMinutes(FailureTtlMinutes);
    }

    private static TimeSpan NormalizeMinutes(int minutes)
    {
        return TimeSpan.FromMinutes(Math.Max(1, minutes));
    }
}
