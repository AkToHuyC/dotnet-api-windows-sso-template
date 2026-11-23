using DotnetApiWindowsSsoTemplate.Application.Roles.DeleteRole;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Endpoints.DeleteRole;

public sealed class DeleteRoleEndpoint(DeleteRoleHandler handler) : Endpoint<DeleteRoleRequest, ErrorOr<Deleted>>
{
    public override void Configure() { Delete("roles/{id:guid}"); Policies(PolicyNames.OnlyAdmins); }
    public override Task<ErrorOr<Deleted>> ExecuteAsync(DeleteRoleRequest req, CancellationToken ct) =>
        handler.HandleAsync(new DeleteRoleCommand(req.Id), ct);
}
