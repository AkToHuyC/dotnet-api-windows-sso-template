using DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Errors;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Models;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Repositories.Contracts;
using ErrorOr;
using Microsoft.EntityFrameworkCore;
using TemplateDbContext = DotnetApiWindowsSsoTemplate.WebApi.Persistence.TemplateDb.TemplateDbContext;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Repositories;

public class RoleRepository(TemplateDbContext db) : IRoleRepository
{
    public ErrorOr<IEnumerable<Role>> GetAll()
    {
        try
        {
            var items = db.Roles
                .AsNoTracking()
                .OrderBy(r => r.Name)
                .ToList();

            return items;
        }
        catch (Exception ex)
        {
            return RoleErrors.DatabaseOperationFailed(nameof(GetAll), ex);
        }
    }

    public ErrorOr<Role> GetById(Guid id)
    {
        try
        {
            var role = db.Roles.AsNoTracking().FirstOrDefault(r => r.Id == id);
            return role is null
                ? RoleErrors.NotFoundById(id)
                : role;
        }
        catch (Exception ex)
        {
            return RoleErrors.DatabaseOperationFailed(nameof(GetById), ex);
        }
    }

    public ErrorOr<Guid> Create(string name, bool isAdmin = false)
    {
        try
        {
            var errors = new List<Error>();
            if (string.IsNullOrWhiteSpace(name))
                errors.Add(RoleErrors.NameIsEmpty());

            if (errors.Count > 0)
                return ErrorOr<Guid>.From(errors);

            var role = new Role
            {
                Id = Guid.NewGuid(),
                Name = name.Trim(),
                IsAdmin = isAdmin
            };

            db.Roles.Add(role);
            db.SaveChanges();

            return role.Id;
        }
        catch (Exception ex)
        {
            return RoleErrors.DatabaseOperationFailed("Create", ex);
        }
    }

    public ErrorOr<Updated> Update(Guid id, string name)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(name))
                return RoleErrors.NameIsEmpty();

            name = name.Trim();

            var role = db.Roles.FirstOrDefault(r => r.Id == id);
            if (role is null)
                return RoleErrors.NotFoundById(id);

            var nameInUse = db.Roles.AsNoTracking()
                .Any(r => r.Id != id && r.Name == name);

            if (nameInUse)
                return RoleErrors.NameAlreadyExists(name);

            role.Name = name;

            db.SaveChanges();
            return Result.Updated;
        }
        catch (Exception ex)
        {
            return RoleErrors.DatabaseOperationFailed(nameof(Update), ex);
        }
    }

    public ErrorOr<Deleted> Delete(Guid id)
    {
        try
        {
            var role = db.Roles.FirstOrDefault(r => r.Id == id);
            if (role is null)
                return RoleErrors.NotFoundById(id);

            var usedInUsers = db.Users.AsNoTracking().Any(u => u.RoleId == id);
            if (usedInUsers)
                return RoleErrors.CannotDeleteInUse(id);

            db.Roles.Remove(role);
            db.SaveChanges();

            return Result.Deleted;
        }
        catch (Exception ex)
        {
            return RoleErrors.DatabaseOperationFailed(nameof(Delete), ex);
        }
    }
}
