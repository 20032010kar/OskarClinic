using System;
using OskarClinic.Application.Pagination;
using OskarClinic.Domain.Enums;
using OskarClinic.Application.Features.Admissions;

namespace OskarClinic.Application.Features.AuthInterfaces;

public interface IAdmissionService
{
    Task<PagedResult<HospitalAdmissionDto>> GetPagedAsync(
        AdmissionFilter filter,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default);

    Task<HospitalAdmissionDto> GetByIdAsync(
        Guid id,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default);

    Task<HospitalAdmissionDto> AdmitAsync(
        CreateAdmissionDto dto,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default);

    Task<HospitalAdmissionDto> DischargeAsync(
        Guid id,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default);
}
