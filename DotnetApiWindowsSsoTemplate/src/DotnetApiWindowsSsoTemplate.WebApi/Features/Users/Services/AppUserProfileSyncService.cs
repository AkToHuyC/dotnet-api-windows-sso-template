using System.Security.Principal;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Models;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Options;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Repositories.Contracts;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Services.Contracts;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Services;

public sealed class AppUserProfileSyncService(
    IDomainUserRepository domainUserRepository,
    IAppUserRepository appUserRepository,
    IMemoryCache memoryCache,
    IOptions<AppUserProfileSyncOptions> options,
    ILogger<AppUserProfileSyncService> logger) : IAppUserProfileSyncService
{
    public async Task<AppUser> RefreshIfStaleAsync(
        AppUser user,
        SecurityIdentifier sid,
        CancellationToken cancellationToken = default)
    {
        var syncOptions = options.Value;
        if (!syncOptions.Enabled)
            return user;

        var cacheKey = GetCacheKey(user.Id);
        if (memoryCache.TryGetValue(cacheKey, out _))
            return user;

        var errorOrDomainUser = domainUserRepository.GetBySid(sid);
        if (errorOrDomainUser.IsError)
        {
            logger.LogWarning(
                "Skipped directory profile sync for app user {UserId}. Directory lookup failed with codes: {ErrorCodes}",
                user.Id,
                string.Join(", ", errorOrDomainUser.Errors.Select(x => x.Code)));

            SetThrottle(cacheKey, syncOptions.GetFailureTtl());
            return user;
        }

        var domainUser = errorOrDomainUser.Value;
        if (ProfileMatches(user, domainUser))
        {
            SetThrottle(cacheKey, syncOptions.GetSuccessTtl());
            return user;
        }

        var errorOrUpdated = await appUserRepository.SyncProfileFromDirectoryAsync(
            user.Id,
            domainUser.Name,
            domainUser.Email,
            cancellationToken);

        if (errorOrUpdated.IsError)
        {
            logger.LogWarning(
                "Skipped directory profile sync for app user {UserId}. Database update failed with codes: {ErrorCodes}",
                user.Id,
                string.Join(", ", errorOrUpdated.Errors.Select(x => x.Code)));

            SetThrottle(cacheKey, syncOptions.GetFailureTtl());
            return user;
        }

        user.Name = domainUser.Name;
        user.Email = domainUser.Email;

        SetThrottle(cacheKey, syncOptions.GetSuccessTtl());
        return user;
    }

    private void SetThrottle(string cacheKey, TimeSpan ttl)
    {
        memoryCache.Set(cacheKey, true, ttl);
    }

    private static string GetCacheKey(Guid userId)
    {
        return $"app-user-directory-sync:{userId:N}";
    }

    private static bool ProfileMatches(AppUser user, DomainUser domainUser)
    {
        return string.Equals(user.Name, domainUser.Name, StringComparison.Ordinal) &&
               string.Equals(user.Email.Value, domainUser.Email.Value, StringComparison.OrdinalIgnoreCase);
    }
}
