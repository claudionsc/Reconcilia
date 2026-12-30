using FluentValidation;

namespace Core.Application.Features.Reconciliations.Commands;

public sealed class CreateReconciliationValidator : AbstractValidator<CreateReconciliationCommand>
{
    public CreateReconciliationValidator()
    {
        RuleFor(x => x.InternalFile).NotNull().SetValidator(new ReceivedFileValidator());
        RuleFor(x => x.ExternalFile).NotNull().SetValidator(new ReceivedFileValidator());
        RuleFor(x => x).Must(x => !string.Equals(x.InternalFile?.FileName,
            x.ExternalFile?.FileName, StringComparison.OrdinalIgnoreCase))
            .WithMessage("Os arquivos devem ter nomes diferentes.");
    }
}

public sealed class ReceivedFileValidator : AbstractValidator<ReceivedFile>
{
    public ReceivedFileValidator()
    {
        RuleFor(x => x.FileName).NotEmpty()
            .Must(name => !string.IsNullOrWhiteSpace(name) &&
                new[] { ".csv", ".txt" }.Contains(Path.GetExtension(name), StringComparer.OrdinalIgnoreCase))
            .WithMessage("O arquivo deve ser CSV ou TXT.");
        RuleFor(x => x.Content).NotEmpty()
            .Must(bytes => bytes is not null && bytes.Length <= 10_000_000)
            .WithMessage("O arquivo deve ter no máximo 10 MB.");
    }
}
