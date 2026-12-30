using Core.Application.Common.Interfaces;
using Core.Domain.Entities;
using FluentValidation;

namespace Core.Application.Features.Reconciliations.Commands;

public sealed class CreateReconciliationHandler(
    IReconciliationRepository repository, IReconciliationFileStore files, IUnitOfWork unitOfWork,
    IValidator<CreateReconciliationCommand> validator)
{
    public async Task<Guid> Handle(CreateReconciliationCommand command, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(command, cancellationToken);
        var reconciliation = new Reconciliation(Guid.NewGuid());
        await repository.AddAsync(reconciliation, cancellationToken);
        await files.SaveAsync(reconciliation.Id, command.InternalFile, command.ExternalFile, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return reconciliation.Id;
    }
}
