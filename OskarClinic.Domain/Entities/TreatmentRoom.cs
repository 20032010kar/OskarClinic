using System;
using OskarClinic.Domain.Enums;
using OskarClinic.Domain.Exceptions;

namespace OskarClinic.Domain.Entities;

public class TreatmentRoom
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string RoomNumber { get; set; } = string.Empty;

    public TreatmentRoomType RoomType { get; set; }
    public int Capacity { get; set; }
    public int OccupiedCount { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<HospitalAdmission> Admissions { get; set; } = new List<HospitalAdmission>();

    public void OccupySpot()
    {
        if (!IsActive)
            throw new DomainException("Кімната лікування неактивна.");

        if (OccupiedCount >= Capacity)
            throw new DomainException("У кімнаті лікування немає вільних місць.");

        OccupiedCount++;
    }

    public void ReleaseSpot()
    {
        if (OccupiedCount > 0)
            OccupiedCount--;
    }
}
