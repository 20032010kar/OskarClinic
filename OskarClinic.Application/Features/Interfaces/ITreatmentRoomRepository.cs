using System;
using OskarClinic.Domain.Entities;

namespace OskarClinic.Application.Interfaces;

public interface ITreatmentRoomRepository
{
    Task<TreatmentRoom?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<TreatmentRoom>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(TreatmentRoom room, CancellationToken ct = default);
    Task UpdateAsync(TreatmentRoom room, CancellationToken ct = default);
}
