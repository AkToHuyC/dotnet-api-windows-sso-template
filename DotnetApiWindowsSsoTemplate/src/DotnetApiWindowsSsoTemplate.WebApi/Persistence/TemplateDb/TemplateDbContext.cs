using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Models;
using Microsoft.EntityFrameworkCore;
using Role = DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Models.Role;

namespace DotnetApiWindowsSsoTemplate.WebApi.Persistence.TemplateDb;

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
