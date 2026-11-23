using System.Security.Principal;
using DotnetApiWindowsSsoTemplate.Domain.Users;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.Application.Users.Repositories;

public interface IAppUserRepository
{

    Task<ErrorOr<AppUser>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ErrorOr<AppUser>> GetBySidAsync(SecurityIdentifier sid, CancellationToken cancellationToken = default);
    Task<ErrorOr<AppUser>> EnsureFirstAdminBySidAsync(SecurityIdentifier sid, CancellationToken cancellationToken = default);
    Task<ErrorOr<IEnumerable<AppUser>>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);
    Task<ErrorOr<AppUserListResult>> GetPageAsync(AppUserListQuery query, CancellationToken cancellationToken = default);
    Task<ErrorOr<IEnumerable<AppUser>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ErrorOr<Updated>> SyncProfileFromDirectoryAsync(Guid userId, string name, Email email, CancellationToken cancellationToken = default);
    Task<ErrorOr<AppUser>> FindForUpdateAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ErrorOr<Updated>> SaveAsync(AppUser user, CancellationToken cancellationToken = default);
    Task<ErrorOr<Deleted>> DeleteAsync(Guid userId, CancellationToken cancellationToken = default);
}
