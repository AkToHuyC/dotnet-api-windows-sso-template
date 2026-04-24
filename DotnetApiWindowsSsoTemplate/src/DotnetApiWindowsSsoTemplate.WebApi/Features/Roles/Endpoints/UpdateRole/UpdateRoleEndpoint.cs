using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Repositories.Contracts;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Endpoints.UpdateRole;

public class UpdateRoleEndpoint(IRoleRepository roleRepository)
    : Endpoint<UpdateRoleRequest, ErrorOr<Updated>>
{
    public override void Configure()
    {
        Put("roles/{id:guid}");
        Policies(PolicyNames.OnlyAdmins);
    }

    public override Task<ErrorOr<Updated>> ExecuteAsync(UpdateRoleRequest req, CancellationToken ct)
    {
        return Task.FromResult(roleRepository.Update(req.Id, req.Name));
    }
}
