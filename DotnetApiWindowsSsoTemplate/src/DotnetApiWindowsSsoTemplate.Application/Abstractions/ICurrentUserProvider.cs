using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.Application.Abstractions;

public sealed record CurrentUser(Guid Id, Guid RoleId, bool IsAdmin);

public interface ICurrentUserProvider
{
    ErrorOr<CurrentUser> GetCurrentUser();
}
