using DotnetApiWindowsSsoTemplate.Domain.Roles;
using DotnetApiWindowsSsoTemplate.Domain.Users;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.Application.Users.RegisterUser;

public interface IUserRegistrationStore
{
    Task<ErrorOr<Guid>> RegisterAsync(DomainUser directoryUser, Role role, CancellationToken ct = default);
}
