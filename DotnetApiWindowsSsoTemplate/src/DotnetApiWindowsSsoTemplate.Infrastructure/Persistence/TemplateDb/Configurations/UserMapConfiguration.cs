using DotnetApiWindowsSsoTemplate.Domain.Users;
using DotnetApiWindowsSsoTemplate.Infrastructure.Persistence.TemplateDb.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DotnetApiWindowsSsoTemplate.Infrastructure.Persistence.TemplateDb.Configurations;

public class UserMapConfiguration : IEntityTypeConfiguration<UserMap>
{
    public void Configure(EntityTypeBuilder<UserMap> b)
    {
        b.ToTable("UserMaps");

        b.HasKey(x => x.Id);

        b.Property(x => x.Sid)
            .HasConversion<SecurityIdentifierConverter>()
            .IsRequired();
        
        b.HasOne<AppUser>()
            .WithOne()
            .HasForeignKey<UserMap>(x => x.Id)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasIndex(x => x.Sid).HasDatabaseName("ix_user_maps_sid");
    }
}
