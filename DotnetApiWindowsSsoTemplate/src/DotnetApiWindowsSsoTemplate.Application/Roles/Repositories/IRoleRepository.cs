using DotnetApiWindowsSsoTemplate.Domain.Roles;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.Application.Roles.Repositories;

public interface IRoleRepository
{
    Task<ErrorOr<IReadOnlyList<Role>>> GetAllAsync(CancellationToken ct = default);
    Task<ErrorOr<Role?>> FindByIdAsync(Guid id, CancellationToken ct = default);
    Task<ErrorOr<bool>> NameExistsAsync(string name, Guid? exceptId = null, CancellationToken ct = default);
    Task<ErrorOr<bool>> IsInUseAsync(Guid id, CancellationToken ct = default);
    Task<ErrorOr<Guid>> AddAsync(Role role, CancellationToken ct = default);
    Task<ErrorOr<Updated>> UpdateAsync(Role role, CancellationToken ct = default);
    Task<ErrorOr<Deleted>> DeleteAsync(Role role, CancellationToken ct = default);
}
