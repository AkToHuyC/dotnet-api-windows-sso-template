using DotnetApiWindowsSsoTemplate.Application.Abstractions;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Services.Contracts;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Services;

public sealed class CurrentUserProvider(ICurrentUserService currentUserService) : ICurrentUserProvider
{
    public ErrorOr<CurrentUser> GetCurrentUser()
    {
        var result = currentUserService.User;
        if (result.IsError)
            return result.Errors;
        return new CurrentUser(result.Value.Id, result.Value.RoleId, result.Value.Role.IsAdmin);
    }
}
