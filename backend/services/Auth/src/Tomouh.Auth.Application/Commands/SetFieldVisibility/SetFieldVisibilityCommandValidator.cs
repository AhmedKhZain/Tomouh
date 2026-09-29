using FluentValidation;
using Tomouh.Auth.Domain.Enums;

namespace Tomouh.Auth.Application.Commands.SetFieldVisibility;

public class SetFieldVisibilityCommandValidator : AbstractValidator<SetFieldVisibilityCommand>
{
    public SetFieldVisibilityCommandValidator()
    {
        RuleFor(x => x.Field)
            .NotEmpty().WithMessage("Field is required.")
            .Must(AccountFields.IsValid)
            .WithMessage($"Field must be one of: {string.Join(", ", AccountFields.All)}.");
    }
}
