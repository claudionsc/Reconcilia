using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.Infra.Persistence.Configurations;

internal sealed class ReconciliationConfiguration : IEntityTypeConfiguration<Reconciliation>
{
    public void Configure(EntityTypeBuilder<Reconciliation> builder)
    {
        builder.ToTable("Reconciliations");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.Status).IsRequired();
        builder.HasIndex(x => x.CreatedAt);
        builder.Ignore(x => x.Items);

        builder.HasMany<ReconciliationItem>("_items")
            .WithOne()
            .HasForeignKey(x => x.ReconciliationId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation("_items").UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasOne(x => x.InternalBatch).WithMany()
            .HasForeignKey("InternalBatchId").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.ExternalBatch).WithMany()
            .HasForeignKey("ExternalBatchId").OnDelete(DeleteBehavior.Restrict);
    }
}
