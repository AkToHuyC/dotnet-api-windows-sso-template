using DotnetApiWindowsSsoTemplate.Application.Roles.Repositories;
using DotnetApiWindowsSsoTemplate.Domain.Roles.Errors;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.Application.Roles.GetRoleById;

public sealed record GetRoleByIdQuery(Guid Id);

public sealed class GetRoleByIdHandler(IRoleRepository roles)
{
    public async Task<ErrorOr<RoleDetails>> HandleAsync(GetRoleByIdQuery query, CancellationToken ct = default)
    {
        var result = await roles.FindByIdAsync(query.Id, ct);
        if (result.IsError) return result.Errors;
        return result.Value is null ? RoleErrors.NotFoundById(query.Id) : RoleDetails.From(result.Value);
    }
}
