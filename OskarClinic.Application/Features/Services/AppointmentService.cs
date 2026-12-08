using FluentValidation;
using OskarClinic.Application.Features.Appointments;
using OskarClinic.Application.Interfaces;
using OskarClinic.Application.Pagination;
using OskarClinic.Domain.Entities;
using OskarClinic.Domain.Enums;

namespace OskarClinic.Application.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IPetRepository _petRepository;
    private readonly IValidator<CreateAppointmentDto> _createValidator;
    private readonly IValidator<UpdateAppointmentDto> _updateValidator;

    public AppointmentService(
        IAppointmentRepository appointmentRepository,
        IPetRepository petRepository,
        IValidator<CreateAppointmentDto> createValidator,
        IValidator<UpdateAppointmentDto> updateValidator)
    {
        _appointmentRepository = appointmentRepository;
        _petRepository = petRepository;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<PagedResult<AppointmentDto>> GetPagedAsync(
        AppointmentFilter filter,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default)
    {
        Guid? ownerIdFilter = currentRole == Role.Admin ? null : currentUserId;
        var paged = await _appointmentRepository.GetPagedAsync(filter, ownerIdFilter, ct);

        return new PagedResult<AppointmentDto>
        {
            Items = paged.Items.Select(MapToDto).ToList(),
            TotalCount = paged.TotalCount,
            Page = paged.Page,
            PageSize = paged.PageSize
        };
    }

    public async Task<AppointmentDto> GetByIdAsync(
        Guid id,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Appointment with id '{id}' was not found.");

        await EnsureCanAccessAsync(appointment, currentUserId, currentRole, ct);
        return MapToDto(appointment);
    }

    public async Task<AppointmentDto> CreateAsync(
        CreateAppointmentDto dto,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default)
    {
        await _createValidator.ValidateAndThrowAsync(dto, ct);

        var pet = await _petRepository.GetByIdAsync(dto.PetId, ct)
            ?? throw new KeyNotFoundException($"Pet with id '{dto.PetId}' was not found.");

        if (currentRole != Role.Admin && pet.OwnerId != currentUserId)
        {
            throw new UnauthorizedAccessException("You cannot book an appointment for another user's pet.");
        }

        var appointment = new Appointment
        {
            Id = Guid.NewGuid(),
            PetId = pet.Id,
            DoctorName = dto.DoctorName.Trim(),
            VisitDate = dto.VisitDate,
            Reason = dto.Reason.Trim(),
            Status = AppointmentStatus.Scheduled,
            Pet = pet
        };

        await _appointmentRepository.AddAsync(appointment, ct);
        return MapToDto(appointment);
    }

    public async Task<AppointmentDto> UpdateAsync(
        Guid id,
        UpdateAppointmentDto dto,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default)
    {
        await _updateValidator.ValidateAndThrowAsync(dto, ct);

        var appointment = await _appointmentRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Appointment with id '{id}' was not found.");

        await EnsureCanAccessAsync(appointment, currentUserId, currentRole, ct);

        appointment.DoctorName = dto.DoctorName.Trim();
        appointment.VisitDate = dto.VisitDate;
        appointment.Reason = dto.Reason.Trim();
        appointment.Diagnosis = dto.Diagnosis;

        if (currentRole == Role.Admin)
        {
            appointment.Status = dto.Status;
        }

        await _appointmentRepository.UpdateAsync(appointment, ct);
        return MapToDto(appointment);
    }

    public async Task CancelAsync(
        Guid id,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Appointment with id '{id}' was not found.");

        await EnsureCanAccessAsync(appointment, currentUserId, currentRole, ct);

        appointment.Status = AppointmentStatus.Cancelled;
        await _appointmentRepository.UpdateAsync(appointment, ct);
    }

    private async Task EnsureCanAccessAsync(
        Appointment appointment,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct)
    {
        if (currentRole == Role.Admin)
        {
            return;
        }

        var ownerId = appointment.Pet?.OwnerId
            ?? (await _petRepository.GetByIdAsync(appointment.PetId, ct))?.OwnerId;

        if (ownerId != currentUserId)
        {
            throw new UnauthorizedAccessException("You do not have permission to access this appointment.");
        }
    }

    private static AppointmentDto MapToDto(Appointment a) => new()
    {
        Id = a.Id,
        PetId = a.PetId,
        DoctorName = a.DoctorName,
        VisitDate = a.VisitDate,
        Reason = a.Reason,
        Diagnosis = a.Diagnosis,
        Status = a.Status
    };
}