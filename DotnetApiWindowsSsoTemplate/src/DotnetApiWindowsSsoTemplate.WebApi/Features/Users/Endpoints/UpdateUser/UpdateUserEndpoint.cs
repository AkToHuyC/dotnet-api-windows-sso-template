using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Services.Contracts;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Repositories.Contracts;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Endpoints.UpdateUser;

public sealed class UpdateUserEndpoint(
    IAppUserRepository appUserRepository,
    ICurrentUserService currentUserService)
    : Endpoint<UpdateUserRequest, ErrorOr<Updated>>
{
    public override void Configure()
    {
        Put("users/{id:guid}");
        Policies(PolicyNames.OnlyAdmins);
    }

    public override async Task<ErrorOr<Updated>> ExecuteAsync(UpdateUserRequest req, CancellationToken ct)
    {
        var errorOrUser = currentUserService.User;
        if (errorOrUser.IsError)
            return errorOrUser.Errors;
        var user = errorOrUser.Value;

        if (user.Id == req.Id)
        {
            return Error.Unauthorized(
                code: "Users.UpdateUser",
                description: "User cannot change their own role");
        }

        return await appUserRepository.ChangeRoleAsync(req.Id, req.RoleId, ct);
    }
}
