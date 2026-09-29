using FluentValidation;

namespace Tomouh.Auth.Application.Commands.AddOrUpdateMetadata;

public class AddOrUpdateMetadataCommandValidator : AbstractValidator<AddOrUpdateMetadataCommand>
{
    public AddOrUpdateMetadataCommandValidator()
    {
        RuleFor(x => x.Key)
            .NotEmpty().WithMessage("Metadata key is required.");

        RuleFor(x => x.Value)
            .NotNull().WithMessage("Metadata value is required.");

        RuleFor(x => x.MetadataType)
            .IsInEnum().WithMessage("Invalid metadata type.");
    }
}
