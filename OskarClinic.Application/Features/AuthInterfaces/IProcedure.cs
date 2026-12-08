using System;
using System.Threading;
using System.Threading.Tasks;
using OskarClinic.Application.Features.Procedures;
using OskarClinic.Application.Pagination;
using OskarClinic.Domain.Enums;

namespace OskarClinic.Application.Interfaces;

public interface IProcedureService
{
    Task<PagedResult<ProcedureDto>> GetPagedAsync(
        ProcedureFilter filter,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default);

    Task<ProcedureDto> GetByIdAsync(
        Guid id,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default);

    Task<ProcedureDto> CreateAsync(
        CreateProcedureDto dto,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default);

    Task<ProcedureDto> CompleteAsync(
        Guid id,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default);
}