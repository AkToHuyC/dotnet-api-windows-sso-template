using System.Security.Principal;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Models;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Repositories.Contracts;

public interface IDomainUserRepository
{
    ErrorOr<DomainUser> GetBySid(SecurityIdentifier sid);
    ErrorOr<DomainUser> GetByEmail(Email email);
    ErrorOr<IEnumerable<DomainUser>> Lookup(string query);
}