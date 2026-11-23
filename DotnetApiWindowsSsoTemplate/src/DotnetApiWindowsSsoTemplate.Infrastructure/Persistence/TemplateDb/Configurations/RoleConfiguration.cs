using DotnetApiWindowsSsoTemplate.Domain.Roles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DotnetApiWindowsSsoTemplate.Infrastructure.Persistence.TemplateDb.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> b)
    {
        b.ToTable("Roles", table => table.HasCheckConstraint("CK_Roles_AdminCanModify", "NOT \"IsAdmin\" OR \"CanModifyData\""));
        b.HasKey(x => x.Id);

        b.Property(x => x.Name)
            .HasMaxLength(256)
            .IsRequired();
        
        b.Property(x => x.IsAdmin)
            .IsRequired();
        b.Property(x => x.CanModifyData)
            .HasDefaultValue(false)
            .IsRequired();

        b.HasIndex(x => x.Name)
            .IsUnique();
    }
}
