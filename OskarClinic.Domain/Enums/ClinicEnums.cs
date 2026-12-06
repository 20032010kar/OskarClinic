namespace OskarClinic.Domain.Enums;

public enum Role
{
    User = 1,
    Admin = 2
}

public enum LocationStatus
{
    AtHome = 1,
    InHospital = 2
}

public enum TreatmentRoomType
{
    Common = 1,
    Critical = 2,
    Isolated = 3
}

public enum AppointmentStatus
{
    Scheduled = 1,
    Completed = 2,
    Cancelled = 3
}

public enum AdmissionStatus
{
    Active = 1,
    Critical = 2,
    Discharged = 3
}

public enum ProcedureStatus
{
    Pending = 1,
    Done = 2,
    Missed = 3
}