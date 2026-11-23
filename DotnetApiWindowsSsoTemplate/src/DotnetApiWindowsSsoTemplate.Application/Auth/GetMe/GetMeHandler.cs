using System.Security.Principal;
using DotnetApiWindowsSsoTemplate.Application.Users.Services;
using DotnetApiWindowsSsoTemplate.Domain.Users;

namespace DotnetApiWindowsSsoTemplate.Application.Auth.GetMe;

public sealed class GetMeHandler(IAppUserProfileSyncService profileSync)
{
    public Task<AppUser> HandleAsync(AppUser user, SecurityIdentifier sid, CancellationToken ct = default) =>
        profileSync.RefreshIfStaleAsync(user, sid, ct);
}
