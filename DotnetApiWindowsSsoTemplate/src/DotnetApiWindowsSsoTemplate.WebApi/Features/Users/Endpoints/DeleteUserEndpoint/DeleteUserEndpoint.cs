using DotnetApiWindowsSsoTemplate.Application.Users.DeleteUser;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Endpoints.DeleteUserEndpoint;

public sealed class DeleteUserEndpoint(DeleteUserHandler handler) : Endpoint<DeleteUserRequest, ErrorOr<Deleted>>
{
    public override void Configure() { Delete("users/{id:guid}"); Policies(PolicyNames.OnlyAdmins); }
    public override Task<ErrorOr<Deleted>> ExecuteAsync(DeleteUserRequest req, CancellationToken ct) =>
        handler.HandleAsync(new DeleteUserCommand(req.Id), ct);
}
