using System;
using OskarClinic.Domain.Enums;

namespace OskarClinic.Application.Features.TreatmentRooms;

public class CreateTreatmentRoomDto
{
    public string RoomNumber { get; set; } = string.Empty;
    public TreatmentRoomType RoomType { get; set; }
    public int Capacity { get; set; }
}