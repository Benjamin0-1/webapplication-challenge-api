using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Entities;

namespace Shared.EntityConfigurations;

public class ClientTypeEntityConfiguration : IEntityTypeConfiguration<ClientTypeEntity>
{
    public void Configure(EntityTypeBuilder<ClientTypeEntity> builder)
    {
        builder.ToTable("ClientTypes");

        builder.HasKey(ct => ct.Id);

        builder.Property(ct => ct.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(ct => ct.Name)
            .IsUnique(); // "Premium", "Regular" etc. should not be duplicated

        // Navigation: one ClientType -> many Users
        builder.HasMany(ct => ct.Clients)
            .WithOne(u => u.ClientType)
            .HasForeignKey(u => u.ClientTypeId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
