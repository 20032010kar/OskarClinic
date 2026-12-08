using FluentValidation;
using OskarClinic.Application.Features.Pets;
using OskarClinic.Application.Interfaces;
using OskarClinic.Application.Pagination;
using OskarClinic.Domain.Entities;
using OskarClinic.Domain.Enums;

namespace OskarClinic.Application.Services;

public class PetService : IPetService
{
    private readonly IPetRepository _petRepository;
    private readonly IValidator<CreatePetDto> _createValidator;
    private readonly IValidator<UpdatePetDto> _updateValidator;

    public PetService(
        IPetRepository petRepository,
        IValidator<CreatePetDto> createValidator,
        IValidator<UpdatePetDto> updateValidator)
    {
        _petRepository = petRepository;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<PagedResult<PetDto>> GetPagedAsync(
        PetFilter filter,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default)
    {
        Guid? ownerIdFilter = currentRole == Role.Admin ? filter.OwnerId : currentUserId;
        var pagedPets = await _petRepository.GetPagedAsync(filter, ownerIdFilter, ct);

        var items = pagedPets.Items.Select(MapToDto).ToList();

        return new PagedResult<PetDto>
        {
            Items = items,
            TotalCount = pagedPets.TotalCount,
            Page = pagedPets.Page,
            PageSize = pagedPets.PageSize
        };
    }

    public async Task<PetDto> GetByIdAsync(
        Guid id,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default)
    {
        var pet = await _petRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Pet with id '{id}' was not found.");

        EnsureCanAccess(pet, currentUserId, currentRole);

        return MapToDto(pet);
    }

    public async Task<PetDto> CreateAsync(
        CreatePetDto dto,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default)
    {
        await _createValidator.ValidateAndThrowAsync(dto, ct);

        var ownerId = currentRole == Role.Admin && dto.OwnerId.HasValue
            ? dto.OwnerId.Value
            : currentUserId;

        var pet = new Pet
        {
            Id = Guid.NewGuid(),
            OwnerId = ownerId,
            Name = dto.Name.Trim(),
            Species = dto.Species.Trim(),
            Breed = dto.Breed.Trim(),
            BirthDate = dto.BirthDate,
            Weight = dto.Weight
        };

        await _petRepository.AddAsync(pet, ct);
        return MapToDto(pet);
    }

    public async Task<PetDto> UpdateAsync(
        Guid id,
        UpdatePetDto dto,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default)
    {
        await _updateValidator.ValidateAndThrowAsync(dto, ct);

        var pet = await _petRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Pet with id '{id}' was not found.");

        EnsureCanAccess(pet, currentUserId, currentRole);

        pet.Name = dto.Name.Trim();
        pet.Species = dto.Species.Trim();
        pet.Breed = dto.Breed.Trim();
        pet.BirthDate = dto.BirthDate;
        pet.Weight = dto.Weight;

        await _petRepository.UpdateAsync(pet, ct);
        return MapToDto(pet);
    }

    public async Task DeleteAsync(
        Guid id,
        Guid currentUserId,
        Role currentRole,
        CancellationToken ct = default)
    {
        var pet = await _petRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Pet with id '{id}' was not found.");

        EnsureCanAccess(pet, currentUserId, currentRole);

        await _petRepository.DeleteAsync(pet, ct);
    }

    private static void EnsureCanAccess(Pet pet, Guid currentUserId, Role currentRole)
    {
        if (currentRole != Role.Admin && pet.OwnerId != currentUserId)
        {
            throw new UnauthorizedAccessException("You do not have permission to access this pet.");
        }
    }

    private static PetDto MapToDto(Pet pet) => new()
    {
        Id = pet.Id,
        OwnerId = pet.OwnerId,
        Name = pet.Name,
        Species = pet.Species,
        Breed = pet.Breed,
        BirthDate = pet.BirthDate,
        Weight = pet.Weight
    };
}