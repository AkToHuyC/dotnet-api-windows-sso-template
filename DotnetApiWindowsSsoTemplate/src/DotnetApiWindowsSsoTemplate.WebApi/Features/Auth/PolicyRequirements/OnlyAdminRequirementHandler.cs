using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Services.Contracts;
using Microsoft.AspNetCore.Authorization;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;


public class OnlyAdminRequirementHandler(IUserContextAccessor userContextAccessor)
    : AuthorizationHandler<OnlyAdminRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OnlyAdminRequirement requirement)
    {
        var errorOrUserContext = userContextAccessor.Current;

        // Если в middleware не удалось построить UserContext (ошибка авторизации и т.п.) — просто выходим.
        if (errorOrUserContext.IsError)
            return Task.CompletedTask;

        var userContext = errorOrUserContext.Value;

        // Не AppUser (нет Id) или нет роли — не админ.
        if (!userContext.IsAppUser || userContext.Role is null)
            return Task.CompletedTask;

        // Если роль помечена как админская — успех.
        if (userContext.Role.IsAdmin)
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}