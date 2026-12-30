using FluentValidation;

namespace Core.Application.Features.Reconciliations.Queries;

public sealed class GetReconciliationQueryValidator : AbstractValidator<GetReconciliationQuery>
{
    public GetReconciliationQueryValidator() => RuleFor(x => x.Id).NotEmpty();
}

public sealed class GetReconciliationResultQueryValidator : AbstractValidator<GetReconciliationResultQuery>
{
    public GetReconciliationResultQueryValidator() => RuleFor(x => x.Id).NotEmpty();
}

public sealed class ListReconciliationsQueryValidator : AbstractValidator<ListReconciliationsQuery>
{
    public ListReconciliationsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x).Must(x => ((long)x.Page - 1) * x.PageSize <= int.MaxValue)
            .WithMessage("A página solicitada excede o limite.");
        RuleFor(x => x.Status).IsInEnum().When(x => x.Status.HasValue);
    }
}
