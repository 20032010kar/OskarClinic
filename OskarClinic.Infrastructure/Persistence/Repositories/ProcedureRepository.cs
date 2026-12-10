using Microsoft.EntityFrameworkCore;
using OskarClinic.Application.Features.Procedures;
using OskarClinic.Application.Interfaces;
using OskarClinic.Application.Pagination;
using OskarClinic.Domain.Entities;

namespace OskarClinic.Infrastructure.Persistence.Repositories;

public class ProcedureRepository : IProcedureRepository
{
    private readonly DataContext _db;

    public ProcedureRepository(DataContext db) => _db = db;

    public Task<Procedure?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.Procedures
            .Include(p => p.Pet)
            .Include(p => p.Admission)
            .Include(p => p.Appointment)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<PagedResult<Procedure>> GetPagedAsync(ProcedureFilter filter, Guid? ownerIdFilter, CancellationToken ct = default)
    {
        var query = _db.Procedures
            .AsNoTracking()
            .Include(p => p.Pet)
            .AsQueryable();

        if (ownerIdFilter.HasValue)
            query = query.Where(p => p.Pet != null && p.Pet.OwnerId == ownerIdFilter.Value);

        if (filter.PetId.HasValue)
            query = query.Where(p => p.PetId == filter.PetId.Value);

        if (filter.AppointmentId.HasValue)
            query = query.Where(p => p.AppointmentId == filter.AppointmentId.Value);

        if (filter.Status.HasValue)
            query = query.Where(p => p.Status == filter.Status.Value);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLower();
            query = query.Where(p => p.Title.ToLower().Contains(search));
        }

        if (filter.ScheduledFrom.HasValue)
            query = query.Where(p => p.ScheduledAt >= filter.ScheduledFrom.Value);

        if (filter.ScheduledTo.HasValue)
            query = query.Where(p => p.ScheduledAt <= filter.ScheduledTo.Value);

        var totalCount = await query.CountAsync(ct);
        const int page = 1;
        const int pageSize = 10;

        var items = await query
            .OrderByDescending(p => p.ScheduledAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<Procedure>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task AddAsync(Procedure procedure, CancellationToken ct = default)
    {
        await _db.Procedures.AddAsync(procedure, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Procedure procedure, CancellationToken ct = default)
    {
        _db.Procedures.Update(procedure);
        await _db.SaveChangesAsync(ct);
    }
}