using System;
using OskarClinic.Application.Pagination;
using OskarClinic.Domain.Enums;

namespace OskarClinic.Application.Features.Admissions;

public class AdmissionFilter:PaginationFilter
{
    public AdmissionStatus? Status { get; set; }
    public DateTime? AdmittedFrom { get; set; }
    public DateTime? AdmittedTo { get; set; }
    public Guid? PetId { get; set; }
    public Guid? TreatmentRoomId { get; set; }
}
