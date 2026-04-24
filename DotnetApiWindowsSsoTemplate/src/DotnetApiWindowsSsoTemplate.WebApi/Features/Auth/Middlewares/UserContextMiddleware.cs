using System.Security.Claims;
using System.Security.Principal;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Errors;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Models;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Services.Contracts;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Repositories.Contracts;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Middlewares;

public class UserContextMiddleware(
    IAppUserRepository appUserRepository,
    IUserContextAccessor userContextAccessor)
    : IMiddleware
{
    public async Task InvokeAsync(HttpContext httpCtx, RequestDelegate next)
    {
        var errorOrSid = GetUserSidFromIdentity(httpCtx.User?.Identity);
        if (errorOrSid.IsError)
        {
            userContextAccessor.Current = AuthErrors.Unauthorized();
            await next(httpCtx);
            return;
        }

        var sid = errorOrSid.Value;

        var errorOrUser = await appUserRepository.GetBySidAsync(sid, httpCtx.RequestAborted);
        if (errorOrUser.IsError)
        {
            var errorOrFirstAdmin = await appUserRepository.EnsureFirstAdminBySidAsync(sid, httpCtx.RequestAborted);
            userContextAccessor.Current = errorOrFirstAdmin.IsError
                ? new UserContext(sid, null)
                : new UserContext(sid, errorOrFirstAdmin.Value);
            await next(httpCtx);
            return;
        }

        var user = errorOrUser.Value;
        userContextAccessor.Current = new UserContext(sid, user);

        await next(httpCtx);
    }

    private static ErrorOr<SecurityIdentifier> GetUserSidFromIdentity(IIdentity? identity)
    {
        if (identity?.IsAuthenticated != true)
            return AuthErrors.Unauthorized();

        if (identity is WindowsIdentity { User: not null } wi)
            return wi.User;

        if (identity is ClaimsIdentity ci)
        {
            var sidValue = ci.FindFirst(ClaimTypes.PrimarySid)?.Value;
            if (!string.IsNullOrWhiteSpace(sidValue))
            {
                try
                {
                    return new SecurityIdentifier(sidValue);
                }
                catch
                {
                    return AuthErrors.Unauthorized();
                }
            }
        }

        return AuthErrors.Unauthorized();
    }
}
