using System.Data;
using System.Security.Principal;
using DotnetApiWindowsSsoTemplate.Domain.Roles;
using DotnetApiWindowsSsoTemplate.Domain.Roles.Errors;
using DotnetApiWindowsSsoTemplate.Domain.Users.Errors;
using DotnetApiWindowsSsoTemplate.Domain.Users;
using DotnetApiWindowsSsoTemplate.Application.Users.Repositories;
using DotnetApiWindowsSsoTemplate.Application.Users.RegisterUser;
using ErrorOr;
using Microsoft.EntityFrameworkCore;
using TemplateDbContext = DotnetApiWindowsSsoTemplate.Infrastructure.Persistence.TemplateDb.TemplateDbContext;

namespace DotnetApiWindowsSsoTemplate.Infrastructure.Users.Repositories;

public class AppUserRepository(
    TemplateDbContext dbContext,
    IDomainUserRepository domainUserRepository) : IAppUserRepository, IUserRegistrationStore
{
    public async Task<ErrorOr<Guid>> RegisterAsync(
        DomainUser directoryUser, Role role, CancellationToken cancellationToken = default)
    {
        try
        {
            var existingMap = await dbContext.UserMaps
                .AsNoTracking().AnyAsync(x => x.Sid == directoryUser.Sid, cancellationToken);
            if (existingMap)
                return AppUserErrors.AlreadyMapped(directoryUser.Sid);

            var user = AppUser.Register(Guid.NewGuid(), directoryUser, role);
            dbContext.Users.Add(user);
            dbContext.UserMaps.Add(new UserMap(directoryUser.Sid, user.Id));
            await dbContext.SaveChangesAsync(cancellationToken);
            return user.Id;
        }
        catch (Exception ex)
        {
            return AppUserErrors.DatabaseOperationFailed(nameof(RegisterAsync), ex);
        }
    }

    public async Task<ErrorOr<AppUser>> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var appUser = await dbContext.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

            return appUser is null
                ? AppUserErrors.NotFoundById(id)
                : appUser;
        }
        catch (Exception ex)
        {
            return AppUserErrors.DatabaseOperationFailed(nameof(GetByIdAsync), ex);
        }
    }

    public async Task<ErrorOr<AppUser>> GetBySidAsync(
        SecurityIdentifier sid,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var appUser = await dbContext.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .FirstOrDefaultAsync(
                    u => dbContext.UserMaps.Any(um => um.Id == u.Id && um.Sid == sid),
                    cancellationToken);

            return appUser is null
                ? AppUserErrors.NotFoundBySid(sid)
                : appUser;
        }
        catch (Exception ex)
        {
            return AppUserErrors.DatabaseOperationFailed(nameof(GetBySidAsync), ex);
        }
    }

    public async Task<ErrorOr<AppUser>> EnsureFirstAdminBySidAsync(
        SecurityIdentifier sid,
        CancellationToken cancellationToken = default)
    {
        var errorOrDomainUser = domainUserRepository.GetBySid(sid);
        if (errorOrDomainUser.IsError)
            return AppUserErrors.DomainUserNotFoundBySid(sid);

        var domainUser = errorOrDomainUser.Value;

        try
        {
            await using var transaction = await dbContext.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

            var existingUser = await dbContext.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(
                    u => dbContext.UserMaps.Any(um => um.Id == u.Id && um.Sid == sid),
                    cancellationToken);

            if (existingUser is not null)
            {
                await transaction.CommitAsync(cancellationToken);
                return existingUser;
            }

            var hasUsers = await dbContext.Users.AnyAsync(cancellationToken);
            if (hasUsers)
                return AppUserErrors.NotFoundBySid(sid);

            var adminRole = await dbContext.Roles
                .FirstOrDefaultAsync(r => r.Name == RoleNames.Administrator, cancellationToken);

            if (adminRole is null)
            {
                adminRole = new Role(Guid.NewGuid(), RoleNames.Administrator, true, true);

                dbContext.Roles.Add(adminRole);
            }

            var newUser = new AppUser
            {
                Id = Guid.NewGuid(),
                Email = domainUser.Email,
                Name = domainUser.Name,
                RoleId = adminRole.Id,
                Role = adminRole,
            };

            dbContext.Users.Add(newUser);
            dbContext.UserMaps.Add(new UserMap(domainUser.Sid, newUser.Id));

            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return newUser;
        }
        catch (Exception ex)
        {
            return AppUserErrors.DatabaseOperationFailed(nameof(EnsureFirstAdminBySidAsync), ex);
        }
    }

    public async Task<ErrorOr<IEnumerable<AppUser>>> GetByIdsAsync(
        IEnumerable<Guid> ids,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var idList = ids.Distinct().ToList();
            if (idList.Count == 0)
                return new List<AppUser>();

            var users = await dbContext.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .Where(u => idList.Contains(u.Id))
                .ToListAsync(cancellationToken);

            return users;
        }
        catch (Exception ex)
        {
            return AppUserErrors.DatabaseOperationFailed(nameof(GetByIdsAsync), ex);
        }
    }

    public async Task<ErrorOr<AppUserListResult>> GetPageAsync(
        AppUserListQuery query,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var page = query.Page > 0 ? query.Page : 1;
            var pageSize = query.PageSize > 0 ? query.PageSize : 20;

            var usersQuery = dbContext.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim();

                usersQuery = usersQuery.Where(u =>
                    EF.Functions.ILike(u.Name, $"%{search}%") ||
                    EF.Functions.ILike(EF.Property<string>(u, nameof(AppUser.Email)), $"%{search}%"));
            }

            if (query.RoleId is Guid roleId)
            {
                usersQuery = usersQuery.Where(u => u.RoleId == roleId);
            }

            var totalCount = await usersQuery.CountAsync(cancellationToken);
            var items = await usersQuery
                .OrderByDescending(u => u.Name)
                .ThenBy(u => u.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new AppUserListResult(items, totalCount);
        }
        catch (Exception ex)
        {
            return AppUserErrors.DatabaseOperationFailed(nameof(GetPageAsync), ex);
        }
    }

    public async Task<ErrorOr<IEnumerable<AppUser>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await dbContext.Users
                .Include(u => u.Role)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            return AppUserErrors.DatabaseOperationFailed(nameof(GetAllAsync), ex);
        }
    }

    public async Task<ErrorOr<Updated>> SyncProfileFromDirectoryAsync(
        Guid userId,
        string name,
        Email email,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

            if (user is null)
                return AppUserErrors.NotFoundById(userId);

            if (string.Equals(user.Name, name, StringComparison.Ordinal) &&
                string.Equals(user.Email.Value, email.Value, StringComparison.OrdinalIgnoreCase))
                return Result.Updated;

            user.UpdateDirectoryProfile(name, email);

            await dbContext.SaveChangesAsync(cancellationToken);

            return Result.Updated;
        }
        catch (Exception ex)
        {
            return AppUserErrors.DatabaseOperationFailed(nameof(SyncProfileFromDirectoryAsync), ex);
        }
    }

    public async Task<ErrorOr<AppUser>> FindForUpdateAsync(
        Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await dbContext.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
            return user is null ? AppUserErrors.NotFoundById(userId) : user;
        }
        catch (Exception ex)
        {
            return AppUserErrors.DatabaseOperationFailed(nameof(FindForUpdateAsync), ex);
        }
    }

    public async Task<ErrorOr<Updated>> SaveAsync(
        AppUser user, CancellationToken cancellationToken = default)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return Result.Updated;
        }
        catch (Exception ex)
        {
            return AppUserErrors.DatabaseOperationFailed(nameof(SaveAsync), ex);
        }
    }

    public async Task<ErrorOr<Deleted>> DeleteAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var removedUser = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
            if (removedUser is null)
                return AppUserErrors.NotFoundById(userId);

            dbContext.Users.Remove(removedUser);
            await dbContext.SaveChangesAsync(cancellationToken);

            return Result.Deleted;
        }
        catch (Exception ex)
        {
            return AppUserErrors.DatabaseOperationFailed(nameof(DeleteAsync), ex);
        }
    }
}
