using FluentValidation;
using OskarClinic.Application.Features.Appointments;

namespace OskarClinic.Application.Validation;

public class CreateAppointmentDtoValidator : AbstractValidator<CreateAppointmentDto>
{
    public CreateAppointmentDtoValidator()
    {
        RuleFor(x => x.PetId).NotEmpty();
        RuleFor(x => x.DoctorName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.VisitDate).NotEmpty();
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}