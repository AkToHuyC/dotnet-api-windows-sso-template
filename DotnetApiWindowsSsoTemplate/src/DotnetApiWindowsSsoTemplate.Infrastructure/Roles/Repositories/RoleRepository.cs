using DotnetApiWindowsSsoTemplate.Application.Roles.Repositories;
using DotnetApiWindowsSsoTemplate.Domain.Roles;
using DotnetApiWindowsSsoTemplate.Domain.Roles.Errors;
using DotnetApiWindowsSsoTemplate.Infrastructure.Persistence.TemplateDb;
using ErrorOr;
using Microsoft.EntityFrameworkCore;

namespace DotnetApiWindowsSsoTemplate.Infrastructure.Roles.Repositories;

public sealed class RoleRepository(TemplateDbContext db) : IRoleRepository
{
    public async Task<ErrorOr<IReadOnlyList<Role>>> GetAllAsync(CancellationToken ct = default)
    {
        try { return await db.Roles.AsNoTracking().OrderBy(x => x.Name).ToListAsync(ct); }
        catch (Exception ex) { return RoleErrors.DatabaseOperationFailed(nameof(GetAllAsync), ex); }
    }

    public async Task<ErrorOr<Role?>> FindByIdAsync(Guid id, CancellationToken ct = default)
    {
        try { return await db.Roles.FirstOrDefaultAsync(x => x.Id == id, ct); }
        catch (Exception ex) { return RoleErrors.DatabaseOperationFailed(nameof(FindByIdAsync), ex); }
    }

    public async Task<ErrorOr<bool>> NameExistsAsync(string name, Guid? exceptId = null, CancellationToken ct = default)
    {
        try { return await db.Roles.AsNoTracking().AnyAsync(x => x.Name == name && (!exceptId.HasValue || x.Id != exceptId.Value), ct); }
        catch (Exception ex) { return RoleErrors.DatabaseOperationFailed(nameof(NameExistsAsync), ex); }
    }

    public async Task<ErrorOr<bool>> IsInUseAsync(Guid id, CancellationToken ct = default)
    {
        try { return await db.Users.AsNoTracking().AnyAsync(x => x.RoleId == id, ct); }
        catch (Exception ex) { return RoleErrors.DatabaseOperationFailed(nameof(IsInUseAsync), ex); }
    }

    public async Task<ErrorOr<Guid>> AddAsync(Role role, CancellationToken ct = default)
    {
        try
        {
            db.Roles.Add(role);
            await db.SaveChangesAsync(ct);
            return role.Id;
        }
        catch (Exception ex) { return RoleErrors.DatabaseOperationFailed(nameof(AddAsync), ex); }
    }

    public async Task<ErrorOr<Updated>> UpdateAsync(Role role, CancellationToken ct = default)
    {
        try
        {
            // The loaded Role is tracked by this scoped DbContext.
            await db.SaveChangesAsync(ct);
            return Result.Updated;
        }
        catch (Exception ex) { return RoleErrors.DatabaseOperationFailed(nameof(UpdateAsync), ex); }
    }

    public async Task<ErrorOr<Deleted>> DeleteAsync(Role role, CancellationToken ct = default)
    {
        try
        {
            db.Roles.Remove(role);
            await db.SaveChangesAsync(ct);
            return Result.Deleted;
        }
        catch (Exception ex) { return RoleErrors.DatabaseOperationFailed(nameof(DeleteAsync), ex); }
    }
}
