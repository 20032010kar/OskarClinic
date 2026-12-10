using FluentValidation;
using OskarClinic.Application.Features.Appointments;

namespace OskarClinic.Application.Validation;

public class UpdateAppointmentDtoValidator : AbstractValidator<UpdateAppointmentDto>
{
    public UpdateAppointmentDtoValidator()
    {
        RuleFor(x => x.DoctorName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.VisitDate).NotEmpty();
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Diagnosis).MaximumLength(1000).When(x => x.Diagnosis is not null);
    }
}