using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Errors;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Services.Contracts;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Models;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Services;

public sealed class CurrentUserService(IUserContextAccessor userContextAccessor) : ICurrentUserService
{
    private ErrorOr<AppUser> _cachedUser;
    private bool _isCached;

    public ErrorOr<AppUser> User
    {
        get
        {
            if (_isCached)
                return _cachedUser;

            var result = ResolveUser();
            _cachedUser = result;
            _isCached = true;
            return result;
        }
    }

    private ErrorOr<AppUser> ResolveUser()
    {
        var errorOrUserContext = userContextAccessor.Current;

        if (errorOrUserContext.IsError)
            return errorOrUserContext.Errors;

        var userContext = errorOrUserContext.Value;

        if (!userContext.IsAppUser || userContext.AppUser is null)
            return AuthErrors.NotAppUser();

        return userContext.AppUser;
    }
}
