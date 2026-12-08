using System;
using OskarClinic.Application.Pagination;
using OskarClinic.Domain.Enums;

namespace OskarClinic.Application.Features.Procedures;

public class ProcedureFilter
{
    public string? Search { get; set; }
    public ProcedureStatus? Status { get; set; }
    public DateTime? ScheduledFrom { get; set; }
    public DateTime? ScheduledTo { get; set; }
    public Guid? PetId { get; set; }
    public Guid? AppointmentId { get; set; }
}
