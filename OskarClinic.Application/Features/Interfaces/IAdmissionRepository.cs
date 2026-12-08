using System;
using OskarClinic.Application.Features.Admissions;
using OskarClinic.Application.Pagination;
using OskarClinic.Domain.Entities;

namespace OskarClinic.Application.Interfaces;

public interface IAdmissionRepository
{
    Task<HospitalAdmission?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<HospitalAdmission>> GetPagedAsync(AdmissionFilter filter, Guid? ownerIdFilter, CancellationToken ct = default);
    Task AddAsync(HospitalAdmission admission, CancellationToken ct = default);
    Task UpdateAsync(HospitalAdmission admission, CancellationToken ct = default);

}
