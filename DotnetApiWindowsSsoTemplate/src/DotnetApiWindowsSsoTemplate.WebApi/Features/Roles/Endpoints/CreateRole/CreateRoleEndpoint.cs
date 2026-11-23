using DotnetApiWindowsSsoTemplate.Application.Roles.CreateRole;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Endpoints.CreateRole;

public sealed class CreateRoleEndpoint(CreateRoleHandler handler) : Endpoint<CreateRoleRequest, ErrorOr<CreateRoleResponse>>
{
    public override void Configure() { Post("roles"); Policies(PolicyNames.OnlyAdmins); }

    public override async Task<ErrorOr<CreateRoleResponse>> ExecuteAsync(CreateRoleRequest req, CancellationToken ct)
    {
        var result = await handler.HandleAsync(new CreateRoleCommand(req.Name, req.IsAdmin, req.CanModifyData), ct);
        return result.IsError ? result.Errors : new CreateRoleResponse(result.Value);
    }
}
