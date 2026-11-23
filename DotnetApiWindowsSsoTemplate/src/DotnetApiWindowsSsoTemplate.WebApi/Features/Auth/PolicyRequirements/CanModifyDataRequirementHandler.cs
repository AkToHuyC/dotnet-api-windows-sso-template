using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;
public sealed class CanModifyDataRequirementHandler(IUserContextAccessor current) : AuthorizationHandler<CanModifyDataRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, CanModifyDataRequirement requirement)
    {
        var user = current.Current;
        if (!user.IsError && user.Value.Role is { } role && (role.IsAdmin || role.CanModifyData))
            context.Succeed(requirement);
        return Task.CompletedTask;
    }
}
