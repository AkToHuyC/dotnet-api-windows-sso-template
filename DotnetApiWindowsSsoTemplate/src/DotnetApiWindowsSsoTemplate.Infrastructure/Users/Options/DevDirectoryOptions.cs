namespace DotnetApiWindowsSsoTemplate.Infrastructure.Users.Options;

public sealed class DevDirectoryOptions
{
    public bool Enabled { get; set; }
    public bool FallbackToLdap { get; set; } = false;
    public List<DevDirectoryUserOptions> Users { get; set; } = [];
}

public sealed class DevDirectoryUserOptions
{
    public string Sid { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
