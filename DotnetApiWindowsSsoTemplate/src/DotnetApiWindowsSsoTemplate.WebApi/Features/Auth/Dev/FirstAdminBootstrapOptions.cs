namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Dev;

/// <summary>Bootstrap only for explicitly configured Windows SID. Disabled by default.</summary>
public sealed class FirstAdminBootstrapOptions
{
    public bool Enabled { get; set; } = false;
    public string Sid { get; set; } = string.Empty;
}
