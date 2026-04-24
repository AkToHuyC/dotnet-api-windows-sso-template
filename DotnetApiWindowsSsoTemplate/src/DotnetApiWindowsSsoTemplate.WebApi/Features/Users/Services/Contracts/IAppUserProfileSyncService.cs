using System.Security.Principal;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Models;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Services.Contracts;

public interface IAppUserProfileSyncService
{
    Task<AppUser> RefreshIfStaleAsync(
        AppUser user,
        SecurityIdentifier sid,
        CancellationToken cancellationToken = default);
}
