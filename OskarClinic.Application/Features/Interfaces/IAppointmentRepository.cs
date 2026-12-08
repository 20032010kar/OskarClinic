using System;
using OskarClinic.Application.Features.Appointments;
using OskarClinic.Application.Pagination;
using OskarClinic.Domain.Entities;

namespace OskarClinic.Application.Interfaces;

public interface IAppointmentRepository
{
    Task<Appointment?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<Appointment>> GetPagedAsync(AppointmentFilter filter, Guid? ownerIdFilter, CancellationToken ct = default);
    Task AddAsync(Appointment appointment, CancellationToken ct = default);
    Task UpdateAsync(Appointment appointment, CancellationToken ct = default);
}
