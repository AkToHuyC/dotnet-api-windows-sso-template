using System.Security.Principal;
using DotnetApiWindowsSsoTemplate.Domain.Users;

namespace DotnetApiWindowsSsoTemplate.Application.Users.Services;

public interface IAppUserProfileSyncService
{
    Task<AppUser> RefreshIfStaleAsync(
        AppUser user,
        SecurityIdentifier sid,
        CancellationToken cancellationToken = default);
}
