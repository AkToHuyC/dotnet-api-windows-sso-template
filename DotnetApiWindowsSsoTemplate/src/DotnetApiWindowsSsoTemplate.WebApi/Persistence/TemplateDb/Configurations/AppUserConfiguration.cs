using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DotnetApiWindowsSsoTemplate.WebApi.Persistence.TemplateDb.Configurations;

public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> b)
    {
        b.ToTable("Users");
        b.HasKey(x => x.Id);

        b.Property(x => x.Name).HasMaxLength(256).IsRequired();
        b.Property(x => x.Email)
            .HasConversion(v => v.Value, v => Email.From(v))
            .HasMaxLength(320)
            .IsRequired();
        
        b.Property(x => x.RoleId)
            .IsRequired();

        b.HasOne(x => x.Role)
            .WithMany()
            .HasForeignKey(x => x.RoleId)
            .OnDelete(DeleteBehavior.Restrict);
        
        b.HasIndex(x => x.Email).IsUnique();
    }
}
