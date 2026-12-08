using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using OskarClinic.Application.Features.TreatmentRooms;
using OskarClinic.Domain.Enums;

namespace OskarClinic.Application.Interfaces;

public interface ITreatmentRoomService
{
    Task<IReadOnlyList<TreatmentRoomDto>> GetAllAsync(CancellationToken ct = default);
    Task<TreatmentRoomDto> CreateAsync(CreateTreatmentRoomDto dto, Role currentRole, CancellationToken ct = default);
}