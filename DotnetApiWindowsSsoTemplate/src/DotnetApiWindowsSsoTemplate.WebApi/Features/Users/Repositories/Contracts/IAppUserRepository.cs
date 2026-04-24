using System.Security.Principal;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Models;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Repositories.Contracts;

public interface IAppUserRepository
{
    Task<ErrorOr<Guid>> CreateAsync(Email email, Guid roleId, CancellationToken cancellationToken = default);
    Task<ErrorOr<AppUser>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ErrorOr<AppUser>> GetBySidAsync(SecurityIdentifier sid, CancellationToken cancellationToken = default);
    Task<ErrorOr<AppUser>> EnsureFirstAdminBySidAsync(SecurityIdentifier sid, CancellationToken cancellationToken = default);
    Task<ErrorOr<IEnumerable<AppUser>>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);
    Task<ErrorOr<AppUserListResult>> GetPageAsync(AppUserListQuery query, CancellationToken cancellationToken = default);
    Task<ErrorOr<IEnumerable<AppUser>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ErrorOr<Updated>> SyncProfileFromDirectoryAsync(Guid userId, string name, Email email, CancellationToken cancellationToken = default);
    Task<ErrorOr<Updated>> ChangeRoleAsync(Guid userId, Guid roleId, CancellationToken cancellationToken = default);
    Task<ErrorOr<Deleted>> DeleteAsync(Guid userId, CancellationToken cancellationToken = default);
}
