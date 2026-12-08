using System;
using OskarClinic.Domain.Enums;

namespace OskarClinic.Application.Features.Admissions;

public class HospitalAdmissionDto
{
    public Guid Id { get; set; }
    public Guid PetId { get; set; }
    public Guid TreatmentRoomId { get; set; }
    public DateTime AdmittedAt { get; set; }
    public DateTime? DischargedAt { get; set; }
    public string Reason { get; set; } = string.Empty;
    public AdmissionStatus Status { get; set; }
}
