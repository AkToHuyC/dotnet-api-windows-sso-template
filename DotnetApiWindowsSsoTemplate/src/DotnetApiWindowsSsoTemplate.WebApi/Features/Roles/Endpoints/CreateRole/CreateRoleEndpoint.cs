using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Repositories.Contracts;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Endpoints.CreateRole;

public class CreateRoleEndpoint(
    IRoleRepository roleRepository)
    : Endpoint<CreateRoleRequest, ErrorOr<CreateRoleResponse>>
{
    public override void Configure()
    {
        Post("roles");
        Policies(PolicyNames.OnlyAdmins);
    }

    public override Task<ErrorOr<CreateRoleResponse>> ExecuteAsync(CreateRoleRequest req, CancellationToken ct)
    {
        var errorOrRoleId = roleRepository.Create(req.Name, false);
        if (errorOrRoleId.IsError)
            return Task.FromResult<ErrorOr<CreateRoleResponse>>(errorOrRoleId.Errors);

        var response = new CreateRoleResponse(errorOrRoleId.Value);
        return Task.FromResult<ErrorOr<CreateRoleResponse>>(response);
    }
}
