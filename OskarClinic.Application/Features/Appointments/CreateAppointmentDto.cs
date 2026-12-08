using System;

namespace OskarClinic.Application.Features.Appointments;

public class CreateAppointmentDto
{
    public Guid PetId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public DateTime VisitDate { get; set; }
    public string Reason { get; set; } = string.Empty;
}
