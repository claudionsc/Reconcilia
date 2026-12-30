using System.Text;
using Core.Application.Common.Interfaces;
using Core.Application.Features.Reconciliations.Commands;
using Core.Application.Features.Reconciliations.Queries;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Core.Domain.Services;

namespace Core.Application.Tests.Features;

public class ReconciliationWorkflowTests
{
    [Fact]
    public async Task CreateThenProcess_PreservesTotalsAndClassifiesInvalidRows()
    {
        var store = new Store();
        var create = new CreateReconciliationHandler(store, store, store, new CreateReconciliationValidator());
        var id = await create.Handle(new CreateReconciliationCommand(
            File("internal.csv", "Id,Amount\nA,10\nA,5\nB,invalid\n"),
            File("external.csv", "Id,Amount\nA,10\nC,3\n")));
        Assert.Equal(ReconciliationStatus.Pending, store.Record!.Status);
        var process = new ProcessReconciliationHandler(store, store, store,
            new ReconciliationMatcherService(), new ProcessReconciliationValidator());
        await process.Handle(new ProcessReconciliationCommand(id));
        Assert.Equal(ReconciliationStatus.Completed, store.Record.Status);
        var duplicate = store.Record.Items.Values.Single(x => x.TransactionIdentifier.Value == "A");
        Assert.Equal(ReconciliationItemStatus.Duplicate, duplicate.Status);
        Assert.Equal(15m, duplicate.InternalAmount);
        Assert.Equal(10m, duplicate.ExternalAmount);
        Assert.Contains(store.Record.Items.Values, x => x.Status == ReconciliationItemStatus.Invalid);
        Assert.Contains(store.Record.Items.Values, x => x.Status == ReconciliationItemStatus.MissingInternal);
        Assert.Equal(3, store.Record.InternalBatch!.TotalRecords);
    }

    [Fact]
    public void Validators_RejectInvalidInputs()
    {
        Assert.False(new ListReconciliationsQueryValidator().Validate(new ListReconciliationsQuery(0, 101)).IsValid);
        Assert.False(new GetReconciliationQueryValidator().Validate(new GetReconciliationQuery(Guid.Empty)).IsValid);
        Assert.False(new ProcessReconciliationValidator().Validate(new ProcessReconciliationCommand(Guid.Empty)).IsValid);
        Assert.False(new CreateReconciliationValidator().Validate(
            new CreateReconciliationCommand(new("a.csv", []), new("a.csv", []))).IsValid);
    }

    private static ReceivedFile File(string name, string content) => new(name, Encoding.UTF8.GetBytes(content));

    private sealed class Store : IReconciliationRepository, IReconciliationFileStore, IUnitOfWork
    {
        public Reconciliation? Record { get; private set; }
        private (ReceivedFile InternalFile, ReceivedFile ExternalFile)? files;
        public Task<Reconciliation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Record?.Id == id ? Record : null);
        public Task<(IReadOnlyList<Reconciliation> Items, int TotalCount)> GetPageAsync(
            int page, int pageSize, ReconciliationStatus? status, CancellationToken cancellationToken = default)
        {
            IReadOnlyList<Reconciliation> items = Record is not null && (status is null || Record.Status == status)
                ? [Record] : [];
            return Task.FromResult((items.Skip((page - 1) * pageSize).Take(pageSize).ToArray()
                as IReadOnlyList<Reconciliation>, items.Count))!;
        }
        public Task AddAsync(Reconciliation reconciliation, CancellationToken cancellationToken = default)
        {
            Record = reconciliation;
            return Task.CompletedTask;
        }
        public void Update(Reconciliation reconciliation) => Record = reconciliation;
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => Task.FromResult(1);
        public Task SaveAsync(Guid id, ReceivedFile internalFile, ReceivedFile externalFile, CancellationToken cancellationToken)
        {
            files = (internalFile, externalFile);
            return Task.CompletedTask;
        }
        public Task<(ReceivedFile InternalFile, ReceivedFile ExternalFile)?> GetAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(files);
    }
}
