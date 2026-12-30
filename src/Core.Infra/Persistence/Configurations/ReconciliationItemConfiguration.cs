using Core.Domain.Entities;
using Core.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.Infra.Persistence.Configurations;

internal sealed class ReconciliationItemConfiguration : IEntityTypeConfiguration<ReconciliationItem>
{
    public void Configure(EntityTypeBuilder<ReconciliationItem> builder)
    {
        builder.ToTable("ReconciliationItems");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.TransactionIdentifier)
            .HasConversion(value => value.Value, value => TransactionIdentifier.Create(value))
            .HasMaxLength(256).IsRequired();
        builder.HasIndex(x => new { x.ReconciliationId, x.TransactionIdentifier }).IsUnique();
        builder.Property(x => x.InternalAmount).HasPrecision(38, 9);
        builder.Property(x => x.ExternalAmount).HasPrecision(38, 9);
    }
}
