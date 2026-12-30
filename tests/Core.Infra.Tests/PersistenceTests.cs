using System.Text;
using Core.Application.Features.Reconciliations.Commands;
using Core.Application.Features.Reconciliations.Queries;
using Core.Domain.Enums;
using Core.Domain.Services;
using Core.Infra.Persistence;
using Core.Infra.Persistence.Repositories;
using Core.Infra.Storage;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Core.Infra.Tests;

public sealed class SqlServerFactAttribute : FactAttribute
{
    public SqlServerFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("RECONCILIA_TEST_CONNECTION")))
            Skip = "Set RECONCILIA_TEST_CONNECTION to a dedicated SQL Server test database.";
    }
}

public class PersistenceTests
{
    [Fact]
    public void Model_ContainsAggregateAndFiles()
    {
        using var context = CreateContext("Server=localhost;Database=Reconcilia;Integrated Security=True");
        var tables = context.Model.GetEntityTypes().Select(x => x.GetTableName()).ToArray();
        Assert.Contains("Reconciliations", tables);
        Assert.Contains("ReconciliationItems", tables);
        Assert.Contains("ImportBatches", tables);
        Assert.Contains("ReconciliationFiles", tables);
    }

    [SqlServerFact]
    public async Task Workflow_RoundTripsAggregateAndFiles()
    {
        using var context = CreateContext(Environment.GetEnvironmentVariable("RECONCILIA_TEST_CONNECTION")!);
        await context.Database.MigrateAsync();
        await using var transaction = await context.Database.BeginTransactionAsync();
        var repository = new ReconciliationRepository(context);
        var files = new ReconciliationFileStore(context);
        var unit = new UnitOfWork(context);
        var create = new CreateReconciliationHandler(repository, files, unit, new CreateReconciliationValidator());
        var id = await create.Handle(new CreateReconciliationCommand(
            File("internal.csv", "Id,Amount\nA,10\nB,5\n"),
            File("external.csv", "Id,Amount\nA,10\nB,7\n")));
        context.ChangeTracker.Clear();

        var process = new ProcessReconciliationHandler(repository, files, unit,
            new ReconciliationMatcherService(), new ProcessReconciliationValidator());
        await process.Handle(new ProcessReconciliationCommand(id));
        context.ChangeTracker.Clear();

        var query = new GetReconciliationHandler(repository, new GetReconciliationQueryValidator());
        var result = await query.Handle(new GetReconciliationQuery(id));
        Assert.NotNull(result);
        Assert.Equal(ReconciliationStatus.Completed, result.Status);
        Assert.Equal(2, result.Items.Count);
        Assert.Contains(result.Items, x => x.Status == ReconciliationItemStatus.Divergent);
        var page = await repository.GetPageAsync(1, 10, ReconciliationStatus.Completed);
        Assert.Contains(page.Items, x => x.Id == id);
        Assert.True(page.TotalCount >= 1);
        await transaction.RollbackAsync();
    }

    private static ReceivedFile File(string name, string content) => new(name, Encoding.UTF8.GetBytes(content));

    private static ReconciliaDbContext CreateContext(string connection) => new(
        new DbContextOptionsBuilder<ReconciliaDbContext>().UseSqlServer(connection).Options);
}
