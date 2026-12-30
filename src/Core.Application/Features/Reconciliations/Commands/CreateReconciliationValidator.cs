using FluentValidation;

namespace Core.Application.Features.Reconciliations.Commands;

public class CreateReconciliationValidator : AbstractValidator<CreateReconciliationCommand>
{
    private static readonly string[] PermittedExtensions = [".csv", ".txt"];

    public CreateReconciliationValidator()
    {
        RuleFor(x => x.InternalFileName)
            .NotEmpty().WithMessage("Nome do arquivo interno é obrigatório.")
            .Must(HaveValidExtension).WithMessage("Arquivo interno deve ser .csv ou .txt");

        RuleFor(x => x.InternalFileContent)
            .NotEmpty().WithMessage("Conteúdo do arquivo interno é obrigatório.")
            .Must(x => x.Length > 0).WithMessage("Arquivo interno não pode ser vazio.")
            .Must(x => x.Length <= 10_000_000).WithMessage("Arquivo interno deve ter no máximo 10MB.");

        RuleFor(x => x.ExternalFileName)
            .NotEmpty().WithMessage("Nome do arquivo externo é obrigatório.")
            .Must(HaveValidExtension).WithMessage("Arquivo externo deve ser .csv ou .txt");

        RuleFor(x => x.ExternalFileContent)
            .NotEmpty().WithMessage("Conteúdo do arquivo externo é obrigatório.")
            .Must(x => x.Length > 0).WithMessage("Arquivo externo não pode ser vazio.")
            .Must(x => x.Length <= 10_000_000).WithMessage("Arquivo externo deve ter no máximo 10MB.");

        RuleFor(x => x)
            .Must(x => !string.Equals(x.InternalFileName, x.ExternalFileName, StringComparison.OrdinalIgnoreCase))
            .WithMessage("Arquivos interno e externo devem ter nomes diferentes.")
            .OverridePropertyName("FileNames");
    }

    private static bool HaveValidExtension(string fileName)
    {
        var ext = Path.GetExtension(fileName);
        return PermittedExtensions.Contains(ext, StringComparer.OrdinalIgnoreCase);
    }
}