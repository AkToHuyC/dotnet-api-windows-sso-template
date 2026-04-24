using DotnetApiWindowsSsoTemplate.WebApi.Common.Extensions;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Repositories.Contracts;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Endpoints.GetRoleById;

public sealed class GetRoleByIdEndpoint(IRoleRepository roleRepository)
    : Endpoint<GetRoleByIdRequest, ErrorOr<GetRoleByIdResponse>>
{
    public override void Configure()
    {
        Get("roles/{id:guid}");
        Policies(PolicyNames.OnlyAdmins);
    }

    public override Task<ErrorOr<GetRoleByIdResponse>> ExecuteAsync(GetRoleByIdRequest req, CancellationToken ct)
    {
        return Task.FromResult(
            roleRepository
                .GetById(req.Id)
                .MapValue(r => new GetRoleByIdResponse(r.Id, r.Name, r.IsAdmin))
        );
    }
}
