using OskarClinic.Application.Features.Pets;
using OskarClinic.Application.Pagination;
using OskarClinic.Domain.Enums;

namespace OskarClinic.Application.Interfaces;

public interface IPetService
{
    Task<PagedResult<PetDto>> GetPagedAsync(PetFilter filter, Guid currentUserId, Role currentRole, CancellationToken ct = default);
    Task<PetDto> GetByIdAsync(Guid id, Guid currentUserId, Role currentRole, CancellationToken ct = default);
    Task<PetDto> CreateAsync(CreatePetDto dto, Guid currentUserId, Role currentRole, CancellationToken ct = default);
    Task<PetDto> UpdateAsync(Guid id, UpdatePetDto dto, Guid currentUserId, Role currentRole, CancellationToken ct = default);
    Task DeleteAsync(Guid id, Guid currentUserId, Role currentRole, CancellationToken ct = default);
}