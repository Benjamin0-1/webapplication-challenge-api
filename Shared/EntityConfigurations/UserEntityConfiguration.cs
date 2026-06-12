using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Entities;

namespace Shared.EntityConfigurations;

public class UserEntityConfiguration : IEntityTypeConfiguration<UserEntity>
{
    public void Configure(EntityTypeBuilder<UserEntity> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.RFC)
            .IsRequired()
            .HasMaxLength(13);

        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(u => u.Password)
            .IsRequired();

        builder.Property(u => u.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Ignore(u => u.Status); // computed property, not a column

        builder.HasIndex(u => u.Email)
            .IsUnique();

        builder.HasIndex(u => u.RFC)
            .IsUnique();

        // Many Users -> one Executive
        builder.HasOne(u => u.Executive)
            .WithMany(e => e.Clients)
            .HasForeignKey(u => u.ExecutiveId)
            .OnDelete(DeleteBehavior.Restrict); // don't cascade-delete clients if executive is removed

        // Many Users -> one ClientType (optional)
        builder.HasOne(u => u.ClientType)
            .WithMany(ct => ct.Clients)
            .HasForeignKey(u => u.ClientTypeId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull); // if ClientType is deleted, set null on user
    }
}