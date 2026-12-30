using Core.Domain.Entities;
using Core.Infra.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.Infra.Persistence.Configurations;

internal sealed class StoredReconciliationFilesConfiguration : IEntityTypeConfiguration<StoredReconciliationFiles>
{
    public void Configure(EntityTypeBuilder<StoredReconciliationFiles> builder)
    {
        builder.ToTable("ReconciliationFiles");
        builder.HasKey(x => x.ReconciliationId);
        builder.Property(x => x.ReconciliationId).ValueGeneratedNever();
        builder.Property(x => x.InternalFileName).HasMaxLength(256).IsRequired();
        builder.Property(x => x.ExternalFileName).HasMaxLength(256).IsRequired();
        builder.Property(x => x.InternalContent).HasColumnType("varbinary(max)").IsRequired();
        builder.Property(x => x.ExternalContent).HasColumnType("varbinary(max)").IsRequired();
        builder.HasOne<Reconciliation>().WithOne()
            .HasForeignKey<StoredReconciliationFiles>(x => x.ReconciliationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
