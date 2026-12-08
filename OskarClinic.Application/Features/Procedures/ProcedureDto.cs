using System;
using OskarClinic.Domain.Enums;

namespace OskarClinic.Application.Features.Procedures;

public class ProcedureDto
{
    public Guid Id { get; set; }
    public Guid PetId { get; set; }
    public Guid? AppointmentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public decimal Price { get; set; }
    public DateTime ScheduledAt { get; set; }
    public ProcedureStatus Status { get; set; }
}
