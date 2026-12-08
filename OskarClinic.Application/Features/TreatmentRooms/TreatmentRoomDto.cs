using System;

namespace OskarClinic.Application.Features.TreatmentRooms;

public class TreatmentRoomDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int OccupiedSpots { get; set; }
    public int AvailableSpots{ get { return Capacity - OccupiedSpots; }
}
}
