using System;

namespace OskarClinic.Application.Features.Pets;

public class CreatePetDto
{
    public string Name { get; set; } = string.Empty;
    public string Species { get; set; } = string.Empty;
    public string Breed { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public double Weight { get; set; }
    public Guid? OwnerId { get; set; }
}
