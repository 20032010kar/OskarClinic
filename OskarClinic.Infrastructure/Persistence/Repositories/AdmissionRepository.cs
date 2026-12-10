using Microsoft.EntityFrameworkCore;
using OskarClinic.Application.Features.Admissions;
using OskarClinic.Application.Interfaces;
using OskarClinic.Application.Pagination;
using OskarClinic.Domain.Entities;

namespace OskarClinic.Infrastructure.Persistence.Repositories;

public class AdmissionRepository : IAdmissionRepository
{
    private readonly DataContext _db;

    public AdmissionRepository(DataContext db) => _db = db;

    public Task<HospitalAdmission?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.HospitalAdmissions
            .Include(a => a.Pet)
            .Include(a => a.TreatmentRoom)
            .FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task<PagedResult<HospitalAdmission>> GetPagedAsync(AdmissionFilter filter, Guid? ownerIdFilter, CancellationToken ct = default)
    {
        var query = _db.HospitalAdmissions
            .AsNoTracking()
            .Include(a => a.Pet)
            .Include(a => a.TreatmentRoom)
            .AsQueryable();

        if (ownerIdFilter.HasValue)
            query = query.Where(a => a.Pet != null && a.Pet.OwnerId == ownerIdFilter.Value);

        if (filter.PetId.HasValue)
            query = query.Where(a => a.PetId == filter.PetId.Value);

        if (filter.TreatmentRoomId.HasValue)
            query = query.Where(a => a.TreatmentRoomId == filter.TreatmentRoomId.Value);

        if (filter.Status.HasValue)
            query = query.Where(a => a.Status == filter.Status.Value);

        if (filter.AdmittedFrom.HasValue)
            query = query.Where(a => a.AdmittedAt >= filter.AdmittedFrom.Value);

        if (filter.AdmittedTo.HasValue)
            query = query.Where(a => a.AdmittedAt <= filter.AdmittedTo.Value);

        var totalCount = await query.CountAsync(ct);
        var page = filter.Page < 1 ? 1 : filter.Page;
        const int pageSize = 10;

        var items = await query
            .OrderByDescending(a => a.AdmittedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<HospitalAdmission>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task AddAsync(HospitalAdmission admission, CancellationToken ct = default)
    {
        await _db.HospitalAdmissions.AddAsync(admission, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(HospitalAdmission admission, CancellationToken ct = default)
    {
        _db.HospitalAdmissions.Update(admission);
        await _db.SaveChangesAsync(ct);
    }
}