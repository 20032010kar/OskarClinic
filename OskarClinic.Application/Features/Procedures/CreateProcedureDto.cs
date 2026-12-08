using System;

namespace OskarClinic.Application.Features.Procedures;

public class CreateProcedureDto
{
    public Guid PetId { get; set; }
    public Guid? AppointmentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public decimal Price { get; set; }
    public DateTime ScheduledAt { get; set; }
}
