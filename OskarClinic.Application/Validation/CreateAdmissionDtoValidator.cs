using FluentValidation;
using OskarClinic.Application.Features.Admissions;

namespace OskarClinic.Application.Validation;

public class CreateAdmissionDtoValidator : AbstractValidator<CreateAdmissionDto>
{
    public CreateAdmissionDtoValidator()
    {
        RuleFor(x => x.PetId).NotEmpty();
        RuleFor(x => x.TreatmentRoomId).NotEmpty();
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}