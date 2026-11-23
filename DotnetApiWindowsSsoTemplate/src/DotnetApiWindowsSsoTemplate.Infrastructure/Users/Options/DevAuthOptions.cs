namespace DotnetApiWindowsSsoTemplate.Infrastructure.Users.Options;

public sealed class DevAuthOptions
{
    public bool Enabled { get; set; }
    public bool SeedUser { get; set; } = true;
    public string Sid { get; set; } = string.Empty;
    public string Name { get; set; } = "Local Admin";
    public string Email { get; set; } = "admin@local.dev";
    public string Role { get; set; } = "Admin";
}
