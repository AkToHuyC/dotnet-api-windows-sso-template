using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Repositories.Contracts;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Endpoints.DeleteUserEndpoint;

public sealed class DeleteUserEndpoint(IAppUserRepository appUserRepository)
    : Endpoint<DeleteUserRequest, ErrorOr<Deleted>>
{
    public override void Configure()
    {
        Delete("users/{id:guid}");
        Policies(PolicyNames.OnlyAdmins);
    }

    public override Task<ErrorOr<Deleted>> ExecuteAsync(DeleteUserRequest req, CancellationToken ct)
    {
        return appUserRepository.DeleteAsync(req.Id, ct);
    }
}
