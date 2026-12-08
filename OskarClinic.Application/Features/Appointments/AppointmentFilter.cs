using System;
using OskarClinic.Domain.Enums;
using OskarClinic.Application.Pagination;

namespace OskarClinic.Application.Features.Appointments;

public class AppointmentFilter
{
    public string? Search { get; set; }
    public AppointmentStatus? Status { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public Guid? PetId { get; set; }
}
