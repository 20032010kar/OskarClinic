using System;

namespace OskarClinic.Application.Features.Admissions;

public class CreateAdmissionDto
{
    public Guid PetId { get; set; }
    public Guid TreatmentRoomId { get; set; }
    public string Reason { get; set; } = string.Empty;
}
