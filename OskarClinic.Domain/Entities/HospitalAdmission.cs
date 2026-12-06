using System;
using OskarClinic.Domain.Enums;
using OskarClinic.Domain.Exceptions;

namespace OskarClinic.Domain.Entities;



public class HospitalAdmission
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PetId { get; set; }
    public Guid TreatmentRoomId { get; set; }
    public DateTime AdmittedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DischargedAt { get; set; }
    public string Reason { get; set; } = string.Empty;
    public AdmissionStatus Status { get; set; } = AdmissionStatus.Active;

    public Pet? Pet { get; set; }
    public TreatmentRoom? TreatmentRoom { get; set; }
    public ICollection<Procedure> Procedures { get; set; } = new List<Procedure>();

    public void Discharge()
    {
        if (Status == AdmissionStatus.Discharged)
            throw new DomainException("Тварину вже виписано зі стаціонару.");

        Status = AdmissionStatus.Discharged;
        DischargedAt = DateTime.UtcNow;
        TreatmentRoom?.ReleaseSpot();
    }
}
