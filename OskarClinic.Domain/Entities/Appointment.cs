using System;
using OskarClinic.Domain.Enums;
using OskarClinic.Domain.Exceptions;

namespace OskarClinic.Domain.Entities;

public class Appointment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PetId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public DateTime VisitDate { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? Diagnosis { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;

    public Pet? Pet { get; set; }
    public ICollection<Procedure> Procedures { get; set; } = new List<Procedure>();
}

