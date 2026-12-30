using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Core.Infra.Persistence;

public sealed class ReconciliaDesignTimeFactory : IDesignTimeDbContextFactory<ReconciliaDbContext>
{
    public ReconciliaDbContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__Reconcilia")
            ?? "Server=localhost;Database=Reconcilia;Integrated Security=True";
        var options = new DbContextOptionsBuilder<ReconciliaDbContext>()
            .UseSqlServer(connection)
            .Options;
        return new ReconciliaDbContext(options);
    }
}
