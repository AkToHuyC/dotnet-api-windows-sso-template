using DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Models;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Models;

public class AppUser
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public required Email Email { get; set; }
    public required Guid RoleId { get; set; }
    public required Role Role { get; set; }
}