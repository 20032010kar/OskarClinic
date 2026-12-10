using Microsoft.EntityFrameworkCore;
using OskarClinic.Application.Interfaces;
using OskarClinic.Domain.Entities;

namespace OskarClinic.Infrastructure.Persistence.Repositories;

public class TreatmentRoomRepository : ITreatmentRoomRepository
{
    private readonly DataContext _db;

    public TreatmentRoomRepository(DataContext db) => _db = db;

    public Task<TreatmentRoom?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.TreatmentRooms.FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<IReadOnlyList<TreatmentRoom>> GetAllAsync(CancellationToken ct = default)
        => await _db.TreatmentRooms.OrderBy(r => r.RoomNumber).ToListAsync(ct);

    public async Task AddAsync(TreatmentRoom room, CancellationToken ct = default)
    {
        await _db.TreatmentRooms.AddAsync(room, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(TreatmentRoom room, CancellationToken ct = default)
    {
        _db.TreatmentRooms.Update(room);
        await _db.SaveChangesAsync(ct);
    }
}