using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Errors;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Services.Contracts;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Services.Contracts;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Endpoints.GetMe;

public class GetMeEndpoint(
    IUserContextAccessor userContextAccessor,
    IAppUserProfileSyncService appUserProfileSyncService)
    : EndpointWithoutRequest<ErrorOr<GetMeResponse>>
{
    public override void Configure()
    {
        Get("auth/me");
    }

    public override async Task<ErrorOr<GetMeResponse>> ExecuteAsync(CancellationToken ct)
    {
        var errorOrUserContext = userContextAccessor.Current;
        if (errorOrUserContext.IsError)
            return errorOrUserContext.Errors;

        var userContext = errorOrUserContext.Value;
        if (!userContext.IsAppUser || userContext.AppUser is null)
            return AuthErrors.NotAppUser();

        var user = await appUserProfileSyncService.RefreshIfStaleAsync(userContext.AppUser, userContext.Sid, ct);
        var role = user.Role;

        return new GetMeResponse(
            user.Id,
            user.Name,
            user.Email.ToString(),
            user.RoleId,
            new GetMeRoleResponse(role.Id, role.Name, role.IsAdmin));
    }
}
