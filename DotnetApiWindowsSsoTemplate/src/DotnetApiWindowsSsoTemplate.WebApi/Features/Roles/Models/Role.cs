namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Models;

public class Role
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public bool IsAdmin { get; set; }
}
