using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using OskarClinic.Application.Features.Admissions;
using OskarClinic.Application.Features.AuthInterfaces;
using OskarClinic.Application.Interfaces;
using OskarClinic.Application.Pagination;
using OskarClinic.Domain.Entities;
using OskarClinic.Domain.Enums;


namespace OskarClinic.Application.Services;

public class AdmissionService : IAdmissionService
{
    private readonly IAdmissionRepository _admissionRepository;
    private readonly IPetRepository _petRepository;
    private readonly ITreatmentRoomRepository _roomRepository;
    private readonly IValidator<CreateAdmissionDto> _createValidator;

    public AdmissionService(
        IAdmissionRepository admissionRepository,
        IPetRepository petRepository,
        ITreatmentRoomRepository roomRepository,
        IValidator<CreateAdmissionDto> createValidator)
    {
        _admissionRepository = admissionRepository;
        _petRepository = petRepository;
        _roomRepository = roomRepository;
        _createValidator = createValidator;
    }

    public async Task<PagedResult<HospitalAdmissionDto>> GetPagedAsync(
        AdmissionFilter filter,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default)
    {
        Guid? ownerIdFilter = currentRole == Role.Admin ? null : currentUserId;
        var paged = await _admissionRepository.GetPagedAsync(filter, ownerIdFilter, ct);

        return new PagedResult<HospitalAdmissionDto>
        {
            Items = paged.Items.Select(MapToDto).ToList(),
            TotalCount = paged.TotalCount,
            Page = paged.Page,
            PageSize = paged.PageSize
        };
    }

    public async Task<HospitalAdmissionDto> GetByIdAsync(
        Guid id,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default)
    {
        var admission = await _admissionRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Admission with id '{id}' was not found.");

        await EnsureCanAccessAsync(admission, currentUserId, currentRole, ct);
        return MapToDto(admission);
    }

    public async Task<HospitalAdmissionDto> AdmitAsync(
        CreateAdmissionDto dto,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default)
    {
        await _createValidator.ValidateAndThrowAsync(dto, ct);

        var pet = await _petRepository.GetByIdAsync(dto.PetId, ct)
            ?? throw new KeyNotFoundException($"Pet with id '{dto.PetId}' was not found.");

        if (currentRole != Role.Admin && pet.OwnerId != currentUserId)
        {
            throw new UnauthorizedAccessException("You cannot admit another user's pet.");
        }

        var room = await _roomRepository.GetByIdAsync(dto.TreatmentRoomId, ct)
            ?? throw new KeyNotFoundException($"Treatment room with id '{dto.TreatmentRoomId}' was not found.");

        room.OccupySpot();

        var admission = new HospitalAdmission
        {
            Id = Guid.NewGuid(),
            PetId = pet.Id,
            TreatmentRoomId = room.Id,
            AdmittedAt = DateTime.UtcNow,
            Reason = dto.Reason.Trim(),
            Status = AdmissionStatus.Active,
            Pet = pet,
            TreatmentRoom = room
        };

        await _roomRepository.UpdateAsync(room, ct);
        await _admissionRepository.AddAsync(admission, ct);

        return MapToDto(admission);
    }

    public async Task<HospitalAdmissionDto> DischargeAsync(
        Guid id,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default)
    {
        var admission = await _admissionRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Admission with id '{id}' was not found.");

        await EnsureCanAccessAsync(admission, currentUserId, currentRole, ct);

        admission.TreatmentRoom ??= await _roomRepository.GetByIdAsync(admission.TreatmentRoomId, ct);
        admission.Discharge();

        if (admission.TreatmentRoom is not null)
        {
            await _roomRepository.UpdateAsync(admission.TreatmentRoom, ct);
        }

        await _admissionRepository.UpdateAsync(admission, ct);
        return MapToDto(admission);
    }

    private async Task EnsureCanAccessAsync(
        HospitalAdmission admission,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct)
    {
        if (currentRole == Role.Admin)
        {
            return;
        }

        var ownerId = admission.Pet?.OwnerId
            ?? (await _petRepository.GetByIdAsync(admission.PetId, ct))?.OwnerId;

        if (ownerId != currentUserId)
        {
            throw new UnauthorizedAccessException("You do not have permission to access this admission.");
        }
    }

    private static HospitalAdmissionDto MapToDto(HospitalAdmission a) => new()
    {
        Id = a.Id,
        PetId = a.PetId,
        TreatmentRoomId = a.TreatmentRoomId,
        AdmittedAt = a.AdmittedAt,
        DischargedAt = a.DischargedAt,
        Reason = a.Reason,
        Status = a.Status
    };
}