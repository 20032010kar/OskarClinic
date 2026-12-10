using Microsoft.EntityFrameworkCore;
using OskarClinic.Application.Features.Pets;
using OskarClinic.Application.Interfaces;
using OskarClinic.Application.Pagination;
using OskarClinic.Domain.Entities;

namespace OskarClinic.Infrastructure.Persistence.Repositories;

public class PetRepository : IPetRepository
{
    private readonly DataContext _db;

    public PetRepository(DataContext db) => _db = db;

    public Task<Pet?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.Pets
            .Include(p => p.Owner)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<PagedResult<Pet>> GetPagedAsync(PetFilter filter, Guid? ownerIdFilter, CancellationToken ct = default)
    {
        var query = _db.Pets.AsNoTracking().Include(p => p.Owner).AsQueryable();

        if (ownerIdFilter.HasValue)
            query = query.Where(p => p.OwnerId == ownerIdFilter.Value);

        if (filter.OwnerId.HasValue)
            query = query.Where(p => p.OwnerId == filter.OwnerId.Value);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLower();
            query = query.Where(p =>
                p.Name.ToLower().Contains(search) ||
                p.Species.ToLower().Contains(search) ||
                (p.Breed != null && p.Breed.ToLower().Contains(search)));
        }

        if (!string.IsNullOrWhiteSpace(filter.Species))
        {
            var species = filter.Species.Trim().ToLower();
            query = query.Where(p => p.Species.ToLower() == species);
        }

        var totalCount = await query.CountAsync(ct);
        var page = filter.Page < 1 ? 1 : filter.Page;
        var pageSize = filter.PageSize < 1 ? 10 : filter.PageSize;

        var items = await query
            .OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<Pet>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task AddAsync(Pet pet, CancellationToken ct = default)
    {
        await _db.Pets.AddAsync(pet, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Pet pet, CancellationToken ct = default)
    {
        _db.Pets.Update(pet);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Pet pet, CancellationToken ct = default)
    {
        _db.Pets.Remove(pet);
        await _db.SaveChangesAsync(ct);
    }
}