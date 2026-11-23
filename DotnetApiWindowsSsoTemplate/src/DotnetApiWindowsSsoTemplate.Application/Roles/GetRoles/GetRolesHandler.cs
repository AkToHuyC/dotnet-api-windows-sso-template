using DotnetApiWindowsSsoTemplate.Application.Roles.Repositories;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.Application.Roles.GetRoles;

public sealed class GetRolesHandler(IRoleRepository roles)
{
    public async Task<ErrorOr<IReadOnlyList<RoleDetails>>> HandleAsync(CancellationToken ct = default)
    {
        var result = await roles.GetAllAsync(ct);
        if (result.IsError) return result.Errors;
        return result.Value.Select(RoleDetails.From).ToList();
    }
}
