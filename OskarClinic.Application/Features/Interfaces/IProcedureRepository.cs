using System;
using OskarClinic.Application.Pagination;
using OskarClinic.Domain.Entities;
using OskarClinic.Application.Features.Procedures;

namespace OskarClinic.Application.Interfaces;

public interface IProcedureRepository
{
    Task<Procedure?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<Procedure>> GetPagedAsync(ProcedureFilter filter, Guid? ownerIdFilter, CancellationToken ct = default);
    Task AddAsync(Procedure procedure, CancellationToken ct = default);
    Task UpdateAsync(Procedure procedure, CancellationToken ct = default);
}
