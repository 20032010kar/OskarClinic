using System;
using OskarClinic.Domain.Enums;
using OskarClinic.Domain.Exceptions;

namespace OskarClinic.Domain.Entities;

public class Pet
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Species { get; set; } = string.Empty;
    public string Breed { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public double Weight { get; set; }
    public LocationStatus LocationStatus { get; set; } = LocationStatus.AtHome;

    public User? Owner { get; set; }
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<HospitalAdmission> Admissions { get; set; } = new List<HospitalAdmission>();
    public ICollection<Procedure> Procedures { get; set; } = new List<Procedure>();
}

