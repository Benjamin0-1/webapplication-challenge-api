using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Entities;

namespace Shared.EntityConfigurations;

public class ExecutiveEntityConfiguration : IEntityTypeConfiguration<ExecutiveEntity>
{
    public void Configure(EntityTypeBuilder<ExecutiveEntity> builder)
    {
        builder.ToTable("Executives");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.LastName)
            .IsRequired()
            .HasMaxLength(100);

        // "RFC" tambien se debe verificar que no existe en la tabla "User".
        builder.Property(e => e.RFC)
            .IsRequired()
            .HasMaxLength(13);

        builder.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(e => e.Password)
            .IsRequired();

        builder.HasIndex(e => e.Email)
            .IsUnique();

        builder.HasIndex(e => e.RFC)
            .IsUnique();

        // Navigation: one Executive -> many Users (defined on the User side, but readable here)
        builder.HasMany(e => e.Clients)
            .WithOne(u => u.Executive)
            .HasForeignKey(u => u.ExecutiveId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}