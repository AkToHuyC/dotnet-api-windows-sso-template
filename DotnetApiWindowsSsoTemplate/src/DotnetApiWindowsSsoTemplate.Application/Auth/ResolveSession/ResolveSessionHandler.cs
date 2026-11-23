using System.Security.Principal;
using DotnetApiWindowsSsoTemplate.Application.Users.Repositories;
using DotnetApiWindowsSsoTemplate.Domain.Users;

namespace DotnetApiWindowsSsoTemplate.Application.Auth.ResolveSession;

public sealed record ResolveSessionQuery(SecurityIdentifier Sid, bool AllowFirstAdminBootstrap);

/// <summary>Resolve authenticated Windows SID to an application user. Unknown SIDs have no application rights.</summary>
public sealed class ResolveSessionHandler(IAppUserRepository users)
{
    public async Task<AppUser?> HandleAsync(ResolveSessionQuery query, CancellationToken ct = default)
    {
        var user = await users.GetBySidAsync(query.Sid, ct);
        if (!user.IsError)
            return user.Value;

        if (!query.AllowFirstAdminBootstrap)
            return null;

        var bootstrapped = await users.EnsureFirstAdminBySidAsync(query.Sid, ct);
        return bootstrapped.IsError ? null : bootstrapped.Value;
    }
}
