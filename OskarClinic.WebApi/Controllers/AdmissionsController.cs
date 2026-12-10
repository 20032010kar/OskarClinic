using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OskarClinic.Application.Features.Admissions;
using OskarClinic.Application.Features.AuthInterfaces;
using OskarClinic.Application.Pagination;
using OskarClinic.Domain.Enums;

namespace OskarClinic.WebApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AdmissionsController : ControllerBase
{
    private readonly IAdmissionService _admissionService;
    private readonly ICurrentUserService _currentUser;

    public AdmissionsController(IAdmissionService admissionService, ICurrentUserService currentUser)
    {
        _admissionService = admissionService;
        _currentUser = currentUser;
    }

    private Guid CurrentUserId => _currentUser.UserId ?? Guid.Empty;
    private Role CurrentRole => _currentUser.Role ?? Role.User;

    [HttpGet]
    public async Task<ActionResult<PagedResult<HospitalAdmissionDto>>> GetPaged([FromQuery] AdmissionFilter filter, CancellationToken ct)
    {
        var result = await _admissionService.GetPagedAsync(filter, CurrentUserId, CurrentRole, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<HospitalAdmissionDto>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _admissionService.GetByIdAsync(id, CurrentUserId, CurrentRole, ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<HospitalAdmissionDto>> Admit([FromBody] CreateAdmissionDto dto, CancellationToken ct)
    {
        var result = await _admissionService.AdmitAsync(dto, CurrentUserId, CurrentRole, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPost("{id:guid}/discharge")]
    public async Task<ActionResult<HospitalAdmissionDto>> Discharge(Guid id, CancellationToken ct)
    {
        var result = await _admissionService.DischargeAsync(id, CurrentUserId, CurrentRole, ct);
        return Ok(result);
    }
}