using FluentValidation;

namespace Core.Application.Features.Reconciliations.Commands;

public sealed class ProcessReconciliationValidator : AbstractValidator<ProcessReconciliationCommand>
{
    public ProcessReconciliationValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
