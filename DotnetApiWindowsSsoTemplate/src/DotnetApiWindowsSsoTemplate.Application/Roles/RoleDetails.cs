using DotnetApiWindowsSsoTemplate.Domain.Roles;

namespace DotnetApiWindowsSsoTemplate.Application.Roles;

public sealed record RoleDetails(Guid Id, string Name, bool IsAdmin, bool CanModifyData)
{
    public static RoleDetails From(Role role) => new(role.Id, role.Name, role.IsAdmin, role.CanModifyData);
}
