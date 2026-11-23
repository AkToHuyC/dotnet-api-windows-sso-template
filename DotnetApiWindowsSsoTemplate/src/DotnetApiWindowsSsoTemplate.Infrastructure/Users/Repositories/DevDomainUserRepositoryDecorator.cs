using LdapDomainUserRepository = DotnetApiWindowsSsoTemplate.Infrastructure.Users.Repositories.DomainUserRepository;
using System.Security.Principal;
using DotnetApiWindowsSsoTemplate.Infrastructure.Users.Options;
using Microsoft.Extensions.Hosting;
using DotnetApiWindowsSsoTemplate.Domain.Users.Errors;
using DotnetApiWindowsSsoTemplate.Domain.Users;
using DotnetApiWindowsSsoTemplate.Application.Users.Repositories;
using ErrorOr;
using Microsoft.Extensions.Options;

namespace DotnetApiWindowsSsoTemplate.Infrastructure.Users.Repositories;

public sealed class DevDomainUserRepositoryDecorator(
    LdapDomainUserRepository inner,
    IHostEnvironment env,
    IOptions<DevAuthOptions> devAuthOptions,
    IOptions<DevDirectoryOptions> devDirectoryOptions) : IDomainUserRepository
{
    public ErrorOr<DomainUser> GetBySid(SecurityIdentifier sid)
    {
        var localUser = GetLocalUsers()
            .FirstOrDefault(x => x.Sid.Value == sid.Value);

        if (localUser is not null)
            return localUser;

        if (UseLocalOnly())
            return DomainUserErrors.NotFoundBySid(sid);

        return inner.GetBySid(sid);
    }

    public ErrorOr<DomainUser> GetByEmail(Email email)
    {
        var localUser = GetLocalUsers()
            .FirstOrDefault(x =>
                x.Email.Value.Equals(email.Value, StringComparison.OrdinalIgnoreCase));

        if (localUser is not null)
            return localUser;

        if (UseLocalOnly())
            return DomainUserErrors.NotFoundByEmail(email);

        return inner.GetByEmail(email);
    }

    public ErrorOr<IEnumerable<DomainUser>> Lookup(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return DomainUserErrors.EmptyQuery();

        var localMatches = FindLocalUsers(query);

        if (UseLocalOnly())
            return localMatches;

        var innerResult = inner.Lookup(query);
        var results = new List<DomainUser>();

        if (!innerResult.IsError)
            results.AddRange(innerResult.Value);

        results.AddRange(localMatches);

        var dedup = results
            .GroupBy(x => x.Sid.Value)
            .Select(x => x.First())
            .ToList();

        if (dedup.Count > 0)
            return dedup;

        return innerResult;
    }

    private bool IsDevEnvironment()
    {
        return env.IsDevelopment();
    }

    private bool UseLocalOnly()
    {
        var options = devDirectoryOptions.Value;
        return IsDevEnvironment() && options.Enabled && !options.FallbackToLdap;
    }

    private IReadOnlyList<DomainUser> GetLocalUsers()
    {
        if (!IsDevEnvironment())
            return [];

        var users = new List<DomainUser>();

        if (devAuthOptions.Value.Enabled &&
            TryBuildUser(
                devAuthOptions.Value.Sid,
                devAuthOptions.Value.Name,
                devAuthOptions.Value.Email,
                out var devAuthUser))
        {
            users.Add(devAuthUser);
        }

        if (devDirectoryOptions.Value.Enabled)
        {
            foreach (var entry in devDirectoryOptions.Value.Users)
            {
                if (TryBuildUser(entry.Sid, entry.Name, entry.Email, out var user))
                    users.Add(user);
            }
        }

        return users
            .GroupBy(x => x.Sid.Value)
            .Select(x => x.First())
            .ToList();
    }

    private List<DomainUser> FindLocalUsers(string query)
    {
        var normalizedQuery = query.Trim();

        return GetLocalUsers()
            .Where(x =>
                x.Name.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase) ||
                x.Email.Value.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    private static bool TryBuildUser(string sid, string name, string email, out DomainUser user)
    {
        try
        {
            user = new DomainUser
            {
                Sid = new SecurityIdentifier(sid),
                Name = name,
                Email = Email.From(email),
            };

            return true;
        }
        catch
        {
            user = default!;
            return false;
        }
    }
}
