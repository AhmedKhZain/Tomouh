using FluentValidation;
using Tomouh.Auth.Domain.Enums;

namespace Tomouh.Auth.Application.Commands.RemoveRole;

public class RemoveRoleCommandValidator : AbstractValidator<RemoveRoleCommand>
{
    public RemoveRoleCommandValidator()
    {
        RuleFor(x => x.Role)
            .NotNull()
            .Must(r => Role.TryFromName(r, out _))
            .WithMessage("Role is required.");

        RuleFor(x => x.TargetUserId)
            .NotEmpty().WithMessage("Target user id is required.");

        RuleFor(x => x.RequestId)
            .NotEmpty().WithMessage("Idempotency key is required.");
    }
}
