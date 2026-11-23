using System.Security.Principal;
using DotnetApiWindowsSsoTemplate.Domain.Users;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.Application.Users.Repositories;

public interface IDomainUserRepository
{
    ErrorOr<DomainUser> GetBySid(SecurityIdentifier sid);
    ErrorOr<DomainUser> GetByEmail(Email email);
    ErrorOr<IEnumerable<DomainUser>> Lookup(string query);
}