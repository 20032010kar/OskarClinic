using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OskarClinic.Application.Features.AuthInterfaces;
using OskarClinic.Application.Features.Pets;
using OskarClinic.Application.Interfaces;
using OskarClinic.Application.Pagination;
using OskarClinic.Domain.Enums;

namespace OskarClinic.WebApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PetsController : ControllerBase
{
    private readonly IPetService _petService;
    private readonly ICurrentUserService _currentUser;

    public PetsController(IPetService petService, ICurrentUserService currentUser)
    {
        _petService = petService;
        _currentUser = currentUser;
    }

    private Guid CurrentUserId => _currentUser.UserId ?? Guid.Empty;
    private Role CurrentRole => _currentUser.Role ?? Role.User;

    [HttpGet]
    public async Task<ActionResult<PagedResult<PetDto>>> GetPaged([FromQuery] PetFilter filter, CancellationToken ct)
    {
        var result = await _petService.GetPagedAsync(filter, CurrentUserId, CurrentRole, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PetDto>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _petService.GetByIdAsync(id, CurrentUserId, CurrentRole, ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<PetDto>> Create([FromBody] CreatePetDto dto, CancellationToken ct)
    {
        var result = await _petService.CreateAsync(dto, CurrentUserId, CurrentRole, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<PetDto>> Update(Guid id, [FromBody] UpdatePetDto dto, CancellationToken ct)
    {
        var result = await _petService.UpdateAsync(id, dto, CurrentUserId, CurrentRole, ct);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _petService.DeleteAsync(id, CurrentUserId, CurrentRole, ct);
        return NoContent();
    }
}