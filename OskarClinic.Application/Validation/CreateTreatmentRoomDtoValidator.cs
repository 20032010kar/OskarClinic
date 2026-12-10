using FluentValidation;
using OskarClinic.Application.Features.TreatmentRooms;

namespace OskarClinic.Application.Validation;

public class CreateTreatmentRoomDtoValidator : AbstractValidator<CreateTreatmentRoomDto>
{
    public CreateTreatmentRoomDtoValidator()
    {
        RuleFor(x => x.RoomNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Capacity).GreaterThan(0);
    }
}