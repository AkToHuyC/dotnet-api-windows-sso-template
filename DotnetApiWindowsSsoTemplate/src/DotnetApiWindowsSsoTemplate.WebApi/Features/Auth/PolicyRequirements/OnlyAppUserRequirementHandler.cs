using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Services.Contracts;
using Microsoft.AspNetCore.Authorization;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;

public class OnlyAppUserRequirementHandler(IUserContextAccessor userContextAccessor)
    : AuthorizationHandler<OnlyAppUserRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context,
        OnlyAppUserRequirement requirement)
    {
        var userCtx = userContextAccessor.Current;
        if (userCtx.IsError || !userCtx.Value.IsAppUser)
            return Task.CompletedTask;

        context.Succeed(requirement);

        return Task.CompletedTask;
    }
}