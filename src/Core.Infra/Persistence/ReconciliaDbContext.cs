using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Core.Infra.Persistence;

public sealed class ReconciliaDbContext(DbContextOptions<ReconciliaDbContext> options) : DbContext(options)
{
    public DbSet<Reconciliation> Reconciliations => Set<Reconciliation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ReconciliaDbContext).Assembly);
    }
}
