using DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DotnetApiWindowsSsoTemplate.WebApi.Persistence.TemplateDb.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> b)
    {
        b.ToTable("Roles");
        b.HasKey(x => x.Id);

        b.Property(x => x.Name)
            .HasMaxLength(256)
            .IsRequired();
        
        b.Property(x => x.IsAdmin)
            .IsRequired();

        b.HasIndex(x => x.Name)
            .IsUnique();
    }
}
