using System;
using OskarClinic.Domain.Enums;
using OskarClinic.Domain.Exceptions;

namespace OskarClinic.Domain.Entities;

public class Procedure
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PetId { get; set; }
    public Guid? AdmissionId { get; set; }
    public Guid? AppointmentId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime ScheduledAt { get; set; }
    public ProcedureStatus Status { get; set; } = ProcedureStatus.Pending;
    public bool IsEmailSent { get; set; }

    public Pet? Pet { get; set; }
    public HospitalAdmission? Admission { get; set; }
    public Appointment? Appointment { get; set; }
}

