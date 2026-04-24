using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Repositories.Contracts;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Endpoints.DeleteRole;

public class DeleteRoleEndpoint(
    IRoleRepository roleRepository)
    : Endpoint<DeleteRoleRequest, ErrorOr<Deleted>>
{
    public override void Configure()
    {
        Delete("roles/{id:guid}");
        Policies(PolicyNames.OnlyAdmins);
    }

    public override Task<ErrorOr<Deleted>> ExecuteAsync(DeleteRoleRequest req, CancellationToken ct)
    {
        return Task.FromResult(roleRepository.Delete(req.Id));
    }
}
