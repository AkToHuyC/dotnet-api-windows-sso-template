using DotnetApiWindowsSsoTemplate.Application.Users.Repositories;
using DotnetApiWindowsSsoTemplate.Domain.Users;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.Application.Users.LookupUsers;

public sealed record LookupUsersQuery(string Query);

public sealed class LookupUsersHandler(IDomainUserRepository directory)
{
    public ErrorOr<IEnumerable<DomainUser>> Handle(LookupUsersQuery query) => directory.Lookup(query.Query);
}
