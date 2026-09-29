using FluentValidation;

namespace Tomouh.Auth.Application.Commands.RemoveMetadata;

public class RemoveMetadataCommandValidator : AbstractValidator<RemoveMetadataCommand>
{
    public RemoveMetadataCommandValidator()
    {
        RuleFor(x => x.Key)
            .NotEmpty().WithMessage("Metadata key is required.");
    }
}
