using FluentValidation;
using OskarClinic.Application.Features.Procedures;

namespace OskarClinic.Application.Validation;

public class CreateProcedureDtoValidator : AbstractValidator<CreateProcedureDto>
{
    public CreateProcedureDtoValidator()
    {
        RuleFor(x => x.PetId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Notes).MaximumLength(1000).When(x => x.Notes is not null);
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ScheduledAt).NotEmpty();
    }
}