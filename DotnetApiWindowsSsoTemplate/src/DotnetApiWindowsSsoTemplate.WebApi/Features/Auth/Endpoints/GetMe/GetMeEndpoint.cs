using DotnetApiWindowsSsoTemplate.Application.Auth.GetMe;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Errors;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Services.Contracts;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Endpoints.GetMe;

public sealed class GetMeEndpoint(IUserContextAccessor userContextAccessor, GetMeHandler handler) : EndpointWithoutRequest<ErrorOr<GetMeResponse>>
{
    public override void Configure() { Get("auth/me"); }
    public override async Task<ErrorOr<GetMeResponse>> ExecuteAsync(CancellationToken ct)
    {
        var current = userContextAccessor.Current;
        if (current.IsError) return current.Errors;
        if (!current.Value.IsAppUser || current.Value.AppUser is null) return AuthErrors.NotAppUser();
        var user = await handler.HandleAsync(current.Value.AppUser, current.Value.Sid, ct);
        var role = user.Role;
        return new GetMeResponse(user.Id, user.Name, user.Email.ToString(), user.RoleId,
            new GetMeRoleResponse(role.Id, role.Name, role.IsAdmin, role.CanModifyData));
    }
}
