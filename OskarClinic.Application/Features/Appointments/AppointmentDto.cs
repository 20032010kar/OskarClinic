using System;
using OskarClinic.Domain.Enums;
namespace OskarClinic.Application.Features.Appointments;

public class AppointmentDto
{
    public Guid Id { get; set; }
    public Guid PetId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public DateTime VisitDate { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? Diagnosis { get; set; }
    public AppointmentStatus Status { get; set; }
}
