using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using OskarClinic.Application.Features.Procedures;
using OskarClinic.Application.Interfaces;
using OskarClinic.Application.Pagination;
using OskarClinic.Domain.Entities;
using OskarClinic.Domain.Enums;

namespace OskarClinic.Application.Services;

public class ProcedureService : IProcedureService
{
    private readonly IProcedureRepository _procedureRepository;
    private readonly IPetRepository _petRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IValidator<CreateProcedureDto> _createValidator;

    public ProcedureService(
        IProcedureRepository procedureRepository,
        IPetRepository petRepository,
        IAppointmentRepository appointmentRepository,
        IValidator<CreateProcedureDto> createValidator)
    {
        _procedureRepository = procedureRepository;
        _petRepository = petRepository;
        _appointmentRepository = appointmentRepository;
        _createValidator = createValidator;
    }

    public async Task<PagedResult<ProcedureDto>> GetPagedAsync(
        ProcedureFilter filter,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default)
    {
        Guid? ownerIdFilter = currentRole == Role.Admin ? null : currentUserId;
        var paged = await _procedureRepository.GetPagedAsync(filter, ownerIdFilter, ct);

        return new PagedResult<ProcedureDto>
        {
            Items = paged.Items.Select(MapToDto).ToList(),
            TotalCount = paged.TotalCount,
            Page = paged.Page,
            PageSize = paged.PageSize
        };
    }

    public async Task<ProcedureDto> GetByIdAsync(
        Guid id,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default)
    {
        var procedure = await _procedureRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Procedure with id '{id}' was not found.");

        await EnsureCanAccessAsync(procedure, currentUserId, currentRole, ct);
        return MapToDto(procedure);
    }

    public async Task<ProcedureDto> CreateAsync(
        CreateProcedureDto dto,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default)
    {
        await _createValidator.ValidateAndThrowAsync(dto, ct);

        var pet = await _petRepository.GetByIdAsync(dto.PetId, ct)
            ?? throw new KeyNotFoundException($"Pet with id '{dto.PetId}' was not found.");

        if (currentRole != Role.Admin && pet.OwnerId != currentUserId)
        {
            throw new UnauthorizedAccessException("You cannot create a procedure for another user's pet.");
        }

        if (dto.AppointmentId.HasValue)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(dto.AppointmentId.Value, ct)
                ?? throw new KeyNotFoundException($"Appointment with id '{dto.AppointmentId.Value}' was not found.");

            if (appointment.PetId != pet.Id)
            {
                throw new ArgumentException("Appointment does not belong to the specified pet.", nameof(dto.AppointmentId));
            }
        }

        var procedure = new Procedure
        {
            Id = Guid.NewGuid(),
            PetId = pet.Id,
            AppointmentId = dto.AppointmentId,
            Title = dto.Name.Trim(),
            ScheduledAt = dto.ScheduledAt == default ? DateTime.UtcNow : dto.ScheduledAt,
            Status = ProcedureStatus.Pending,
            IsEmailSent = false,
            Pet = pet
        };

        await _procedureRepository.AddAsync(procedure, ct);

        var result = MapToDto(procedure);
        result.Notes = dto.Notes;
        result.Price = dto.Price;
        return result;
    }

    public async Task<ProcedureDto> CompleteAsync(
        Guid id,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default)
    {
        var procedure = await _procedureRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Procedure with id '{id}' was not found.");

        await EnsureCanAccessAsync(procedure, currentUserId, currentRole, ct);

        procedure.Status = ProcedureStatus.Done;
        await _procedureRepository.UpdateAsync(procedure, ct);

        return MapToDto(procedure);
    }

    private async Task EnsureCanAccessAsync(
        Procedure procedure,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct)
    {
        if (currentRole == Role.Admin)
        {
            return;
        }

        var ownerId = procedure.Pet?.OwnerId
            ?? (await _petRepository.GetByIdAsync(procedure.PetId, ct))?.OwnerId;

        if (ownerId != currentUserId)
        {
            throw new UnauthorizedAccessException("You do not have permission to access this procedure.");
        }
    }

    private static ProcedureDto MapToDto(Procedure p) => new()
    {
        Id = p.Id,
        PetId = p.PetId,
        AppointmentId = p.AppointmentId,
        Name = p.Title,
        ScheduledAt = p.ScheduledAt,
        Status = p.Status
    };
}