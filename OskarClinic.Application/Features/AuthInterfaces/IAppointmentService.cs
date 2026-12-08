using OskarClinic.Application.Features.Appointments;
using OskarClinic.Application.Pagination;
using OskarClinic.Domain.Enums;

namespace OskarClinic.Application.Interfaces;

public interface IAppointmentService
{
    Task<PagedResult<AppointmentDto>> GetPagedAsync(
        AppointmentFilter filter,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default);

    Task<AppointmentDto> GetByIdAsync(
        Guid id,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default);

    Task<AppointmentDto> CreateAsync(
        CreateAppointmentDto dto,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default);

    Task<AppointmentDto> UpdateAsync(
        Guid id,
        UpdateAppointmentDto dto,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default);

    Task CancelAsync(
        Guid id,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default);
}