using DotnetApiWindowsSsoTemplate.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Role = DotnetApiWindowsSsoTemplate.Domain.Roles.Role;

namespace DotnetApiWindowsSsoTemplate.Infrastructure.Persistence.TemplateDb;

public class TemplateDbContext(DbContextOptions<TemplateDbContext> options) : Microsoft.EntityFrameworkCore.DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<UserMap> UserMaps => Set<UserMap>();
    public DbSet<Role> Roles => Set<Role>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TemplateDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
