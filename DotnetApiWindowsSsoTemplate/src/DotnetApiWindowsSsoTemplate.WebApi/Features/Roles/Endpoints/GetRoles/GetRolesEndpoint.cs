using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Repositories.Contracts;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Endpoints.GetRoles;

public class GetRolesEndpoint(
    IRoleRepository roleRepository)
    : EndpointWithoutRequest<ErrorOr<IEnumerable<GetRolesResponse>>>
{
    public override void Configure()
    {
        Get("roles");
        Policies(PolicyNames.OnlyAdmins);
    }

    public override Task<ErrorOr<IEnumerable<GetRolesResponse>>> ExecuteAsync(CancellationToken ct)
    {
        var errorOrRoles = roleRepository.GetAll();
        if (errorOrRoles.IsError)
            return Task.FromResult<ErrorOr<IEnumerable<GetRolesResponse>>>(errorOrRoles.Errors);

        var response = errorOrRoles.Value
            .Select(r => new GetRolesResponse(r.Id, r.Name, r.IsAdmin))
            .ToList();

        return Task.FromResult<ErrorOr<IEnumerable<GetRolesResponse>>>(response);
    }
}
