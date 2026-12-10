using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OskarClinic.Application.Features.AuthInterfaces;
using OskarClinic.Application.Features.Procedures;
using OskarClinic.Application.Interfaces;
using OskarClinic.Application.Pagination;
using OskarClinic.Domain.Enums;

namespace OskarClinic.WebApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProceduresController : ControllerBase
{
    private readonly IProcedureService _procedureService;
    private readonly ICurrentUserService _currentUser;

    public ProceduresController(IProcedureService procedureService, ICurrentUserService currentUser)
    {
        _procedureService = procedureService;
        _currentUser = currentUser;
    }

    private Guid CurrentUserId => _currentUser.UserId ?? Guid.Empty;
    private Role CurrentRole => _currentUser.Role ?? Role.User;

    [HttpGet]
    public async Task<ActionResult<PagedResult<ProcedureDto>>> GetPaged([FromQuery] ProcedureFilter filter, CancellationToken ct)
    {
        var result = await _procedureService.GetPagedAsync(filter, CurrentUserId, CurrentRole, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProcedureDto>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _procedureService.GetByIdAsync(id, CurrentUserId, CurrentRole, ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<ProcedureDto>> Create([FromBody] CreateProcedureDto dto, CancellationToken ct)
    {
        var result = await _procedureService.CreateAsync(dto, CurrentUserId, CurrentRole, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPost("{id:guid}/complete")]
    public async Task<ActionResult<ProcedureDto>> Complete(Guid id, CancellationToken ct)
    {
        var result = await _procedureService.CompleteAsync(id, CurrentUserId, CurrentRole, ct);
        return Ok(result);
    }
}