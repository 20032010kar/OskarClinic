using System;
using OskarClinic.Application.Pagination;
using OskarClinic.Domain.Entities;
using OskarClinic.Application.Features.Pets;

namespace OskarClinic.Application.Interfaces;

public interface IPetRepository
{
    Task<Pet?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<Pet>> GetPagedAsync(PetFilter filter, Guid? ownerIdFilter, CancellationToken ct = default);
    Task AddAsync(Pet pet, CancellationToken ct = default);
    Task UpdateAsync(Pet pet, CancellationToken ct = default);
    Task DeleteAsync(Pet pet, CancellationToken ct = default);
}
