using FluentValidation;
using OskarClinic.Application.Features.Pets;

namespace OskarClinic.Application.Validation;

public class CreatePetDtoValidator : AbstractValidator<CreatePetDto>
{
    public CreatePetDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Pet name is required.")
            .MaximumLength(100).WithMessage("Pet name must be at most 100 characters.");

        RuleFor(x => x.Species)
            .NotEmpty().WithMessage("Species is required.")
            .MaximumLength(50).WithMessage("Species must be at most 50 characters.");

        RuleFor(x => x.Breed)
            .NotEmpty().WithMessage("Breed is required.")
            .MaximumLength(100).WithMessage("Breed must be at most 100 characters.");

        RuleFor(x => x.BirthDate)
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Birth date cannot be in the future.");

        RuleFor(x => x.Weight)
            .GreaterThan(0).WithMessage("Weight must be greater than 0.");
    }
}