using DotnetApiWindowsSsoTemplate.Domain.Roles;

namespace DotnetApiWindowsSsoTemplate.Domain.Users;

public class AppUser
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public required Email Email { get; set; }
    public required Guid RoleId { get; set; }
    public required Role Role { get; set; }

    public static AppUser Register(Guid id, DomainUser directoryUser, Role role) => new()
    {
        Id = id,
        Name = directoryUser.Name,
        Email = directoryUser.Email,
        RoleId = role.Id,
        Role = role
    };

    public void ChangeRole(Role role)
    {
        ArgumentNullException.ThrowIfNull(role);
        Role = role;
        RoleId = role.Id;
    }

    public void UpdateDirectoryProfile(string name, Email email)
    {
        Name = name;
        Email = email;
    }
}