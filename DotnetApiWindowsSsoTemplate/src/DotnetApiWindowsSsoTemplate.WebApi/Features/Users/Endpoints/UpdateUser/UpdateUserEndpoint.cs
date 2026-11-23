using DotnetApiWindowsSsoTemplate.Application.Users.UpdateUser;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Endpoints.UpdateUser;

public sealed class UpdateUserEndpoint(UpdateUserHandler handler) : Endpoint<UpdateUserRequest, ErrorOr<Updated>>
{
    public override void Configure() { Put("users/{id:guid}"); Policies(PolicyNames.OnlyAdmins); }
    public override Task<ErrorOr<Updated>> ExecuteAsync(UpdateUserRequest req, CancellationToken ct) =>
        handler.HandleAsync(new UpdateUserCommand(req.Id, req.RoleId), ct);
}
