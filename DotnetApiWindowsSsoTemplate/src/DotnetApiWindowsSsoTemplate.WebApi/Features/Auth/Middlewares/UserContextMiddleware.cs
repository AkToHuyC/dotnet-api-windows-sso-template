using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Dev;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Security.Principal;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Errors;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Models;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Services.Contracts;
using DotnetApiWindowsSsoTemplate.Application.Auth.ResolveSession;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Middlewares;

public class UserContextMiddleware(
    ResolveSessionHandler resolveSession,
    IUserContextAccessor userContextAccessor,
    IOptions<FirstAdminBootstrapOptions> bootstrapOptions)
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

        var bootstrap = bootstrapOptions.Value;
        var mayBootstrap = bootstrap.Enabled &&
            string.Equals(bootstrap.Sid, sid.Value, StringComparison.OrdinalIgnoreCase);

        var user = await resolveSession.HandleAsync(
            new ResolveSessionQuery(sid, mayBootstrap), httpCtx.RequestAborted);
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
