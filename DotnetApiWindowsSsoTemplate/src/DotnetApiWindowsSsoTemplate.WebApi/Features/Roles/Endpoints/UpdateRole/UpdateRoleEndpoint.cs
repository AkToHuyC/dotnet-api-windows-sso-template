using DotnetApiWindowsSsoTemplate.Application.Roles.UpdateRole;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Endpoints.UpdateRole;

public sealed class UpdateRoleEndpoint(UpdateRoleHandler handler) : Endpoint<UpdateRoleRequest, ErrorOr<Updated>>
{
    public override void Configure() { Put("roles/{id:guid}"); Policies(PolicyNames.OnlyAdmins); }
    public override Task<ErrorOr<Updated>> ExecuteAsync(UpdateRoleRequest req, CancellationToken ct) =>
        handler.HandleAsync(new UpdateRoleCommand(req.Id, req.Name, req.IsAdmin, req.CanModifyData), ct);
}
