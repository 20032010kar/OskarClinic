using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using OskarClinic.Application.Features.TreatmentRooms;
using OskarClinic.Application.Interfaces;
using OskarClinic.Domain.Entities;
using OskarClinic.Domain.Enums;

namespace OskarClinic.Application.Services;

public class TreatmentRoomService : ITreatmentRoomService
{
    private readonly ITreatmentRoomRepository _roomRepository;
    private readonly IValidator<CreateTreatmentRoomDto> _createValidator;

    public TreatmentRoomService(
        ITreatmentRoomRepository roomRepository,
        IValidator<CreateTreatmentRoomDto> createValidator)
    {
        _roomRepository = roomRepository;
        _createValidator = createValidator;
    }

    public async Task<IReadOnlyList<TreatmentRoomDto>> GetAllAsync(CancellationToken ct = default)
    {
        var rooms = await _roomRepository.GetAllAsync(ct);
        return rooms.Select(MapToDto).ToList();
    }

    public async Task<TreatmentRoomDto> CreateAsync(
        CreateTreatmentRoomDto dto,
        Role currentRole,
        CancellationToken ct = default)
    {
        if (currentRole != Role.Admin)
        {
            throw new UnauthorizedAccessException("Only Admin can create treatment rooms.");
        }

        await _createValidator.ValidateAndThrowAsync(dto, ct);

        var room = new TreatmentRoom
        {
            Id = Guid.NewGuid(),
            RoomNumber = dto.RoomNumber.Trim(),
            Capacity = dto.Capacity,
            OccupiedCount = 0,
            IsActive = true
        };

        await _roomRepository.AddAsync(room, ct);
        return MapToDto(room);
    }

    private static TreatmentRoomDto MapToDto(TreatmentRoom r) => new()
    {
        Id = r.Id,
        Name = r.RoomNumber,
        Capacity = r.Capacity,
        OccupiedSpots = r.OccupiedCount
    };
}