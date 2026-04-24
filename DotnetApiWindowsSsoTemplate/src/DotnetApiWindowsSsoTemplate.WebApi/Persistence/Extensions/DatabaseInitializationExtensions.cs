using System.Security.Principal;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Dev;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Roles;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Models;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TemplateDbContext = DotnetApiWindowsSsoTemplate.WebApi.Persistence.TemplateDb.TemplateDbContext;

namespace DotnetApiWindowsSsoTemplate.WebApi.Persistence.Extensions;

public static class DatabaseInitializationExtensions
{
    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TemplateDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

        try
        {
            await db.Database.MigrateAsync();

            if (!app.Environment.IsDevelopment())
                return;

            var devAuth = scope.ServiceProvider.GetRequiredService<IOptions<DevAuthOptions>>().Value;

            if (!devAuth.Enabled)
                return;

            var devEmail = Email.From(devAuth.Email);
            var devSid = new SecurityIdentifier(devAuth.Sid);

            if (!devAuth.SeedUser)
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

            var role = await db.Roles.FirstOrDefaultAsync(x => x.Name == devAuth.Role);
            if (role is null)
            {
                role = new Role
                {
                    Id = Guid.NewGuid(),
                    Name = devAuth.Role,
                    IsAdmin = string.Equals(devAuth.Role, RoleNames.Administrator, StringComparison.OrdinalIgnoreCase)
                };

                db.Roles.Add(role);
            }

            var user = await db.Users.FirstOrDefaultAsync(x => x.Email == devEmail);
            if (user is null)
            {
                user = new AppUser
                {
                    Id = Guid.NewGuid(),
                    Name = devAuth.Name,
                    Email = devEmail,
                    Role = role,
                    RoleId = role.Id
                };

                db.Users.Add(user);
            }
            else
            {
                user.Name = devAuth.Name;
                user.Email = devEmail;
                user.Role = role;
                user.RoleId = role.Id;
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
            logger.LogError(ex, "Ошибка при инициализации базы данных");
            throw;
        }
    }
}
