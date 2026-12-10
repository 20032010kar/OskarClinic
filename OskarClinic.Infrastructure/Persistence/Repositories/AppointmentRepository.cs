using Microsoft.EntityFrameworkCore;
using OskarClinic.Application.Features.Appointments;
using OskarClinic.Application.Interfaces;
using OskarClinic.Application.Pagination;
using OskarClinic.Domain.Entities;

namespace OskarClinic.Infrastructure.Persistence.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly DataContext _db;

    public AppointmentRepository(DataContext db) => _db = db;

    public Task<Appointment?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.Appointments
            .Include(a => a.Pet)
            .FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task<PagedResult<Appointment>> GetPagedAsync(AppointmentFilter filter, Guid? ownerIdFilter, CancellationToken ct = default)
    {
        var query = _db.Appointments.AsNoTracking().Include(a => a.Pet).AsQueryable();

        if (ownerIdFilter.HasValue)
            query = query.Where(a => a.Pet != null && a.Pet.OwnerId == ownerIdFilter.Value);

        if (filter.PetId.HasValue)
            query = query.Where(a => a.PetId == filter.PetId.Value);

        if (filter.Status.HasValue)
            query = query.Where(a => a.Status == filter.Status.Value);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLower();
            query = query.Where(a =>
                a.DoctorName.ToLower().Contains(search) ||
                a.Reason.ToLower().Contains(search));
        }

        if (filter.FromDate.HasValue)
            query = query.Where(a => a.VisitDate >= filter.FromDate.Value);

        if (filter.ToDate.HasValue)
            query = query.Where(a => a.VisitDate <= filter.ToDate.Value);

        var totalCount = await query.CountAsync(ct);
        const int page = 1;
        const int pageSize = 10;

        var items = await query
            .OrderByDescending(a => a.VisitDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<Appointment>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task AddAsync(Appointment appointment, CancellationToken ct = default)
    {
        await _db.Appointments.AddAsync(appointment, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Appointment appointment, CancellationToken ct = default)
    {
        _db.Appointments.Update(appointment);
        await _db.SaveChangesAsync(ct);
    }
}