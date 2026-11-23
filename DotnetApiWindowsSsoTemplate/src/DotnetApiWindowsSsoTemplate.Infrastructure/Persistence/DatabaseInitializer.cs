using Microsoft.Extensions.Logging;
using System.Security.Principal;
using DotnetApiWindowsSsoTemplate.Domain.Roles;
using DotnetApiWindowsSsoTemplate.Domain.Users;
using DotnetApiWindowsSsoTemplate.Infrastructure.Persistence.TemplateDb;
using Microsoft.EntityFrameworkCore;

namespace DotnetApiWindowsSsoTemplate.Infrastructure.Persistence;

/// <summary>Test/development-only seed input, never persisted as configuration in Infrastructure.</summary>
public sealed record DevelopmentSeedOptions(bool SeedUser, string Sid, string Name, string Email, string Role);

/// <summary>Database migrations and demo user seeding are persistence concerns, not HTTP concerns.</summary>
public sealed class DatabaseInitializer(TemplateDbContext db, ILogger<DatabaseInitializer> logger)
{
    public async Task InitializeAsync(DevelopmentSeedOptions? seed, CancellationToken ct = default)
    {
        try
        {
            await db.Database.MigrateAsync(ct);
            if (seed is null)
                return;

            var devEmail = Email.From(seed.Email);
            var devSid = new SecurityIdentifier(seed.Sid);

            if (!seed.SeedUser)
            {
                var existingMaps = await db.UserMaps
                    .Where(x => x.Sid == devSid)
                    .ToListAsync();

                if (existingMaps.Count > 0)
                    db.UserMaps.RemoveRange(existingMaps);

                var existingUser = await db.Users
                    .FirstOrDefaultAsync(x => x.Email == devEmail);

                if (existingUser is not null)
                {
                    var userMaps = await db.UserMaps
                        .Where(x => x.Id == existingUser.Id)
                        .ToListAsync();

                    if (userMaps.Count > 0)
                        db.UserMaps.RemoveRange(userMaps);

                    db.Users.Remove(existingUser);
                }

                await db.SaveChangesAsync();
                return;
            }

            var role = await db.Roles.FirstOrDefaultAsync(x => x.Name == seed.Role);
            if (role is null)
            {
                role = new Role(
                    Guid.NewGuid(),
                    seed.Role,
                    string.Equals(seed.Role, RoleNames.Administrator, StringComparison.OrdinalIgnoreCase),
                    string.Equals(seed.Role, RoleNames.Administrator, StringComparison.OrdinalIgnoreCase));

                db.Roles.Add(role);
            }

            var user = await db.Users.FirstOrDefaultAsync(x => x.Email == devEmail);
            if (user is null)
            {
                user = AppUser.Register(Guid.NewGuid(), new DomainUser
                {
                    Sid = devSid,
                    Name = seed.Name,
                    Email = devEmail
                }, role);

                db.Users.Add(user);
            }
            else
            {
                user.UpdateDirectoryProfile(seed.Name, devEmail);
                user.ChangeRole(role);
            }

            var existingMap = await db.UserMaps
                .FirstOrDefaultAsync(x => x.Id == user.Id || x.Sid == devSid);

            if (existingMap is null)
            {
                db.UserMaps.Add(new UserMap(devSid, user.Id));
            }
            else if (existingMap.Id != user.Id || existingMap.Sid.Value != devSid.Value)
            {
                db.UserMaps.Remove(existingMap);
                db.UserMaps.Add(new UserMap(devSid, user.Id));
            }

            await db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Database initialization failed");
            throw;
        }
    }
}
