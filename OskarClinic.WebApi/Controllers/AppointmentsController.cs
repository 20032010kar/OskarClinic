using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OskarClinic.Application.Features.Appointments;
using OskarClinic.Application.Features.AuthInterfaces;
using OskarClinic.Application.Interfaces;
using OskarClinic.Application.Pagination;
using OskarClinic.Domain.Enums;

namespace OskarClinic.WebApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;
    private readonly ICurrentUserService _currentUser;

    public AppointmentsController(IAppointmentService appointmentService, ICurrentUserService currentUser)
    {
        _appointmentService = appointmentService;
        _currentUser = currentUser;
    }

    private Guid CurrentUserId => _currentUser.UserId ?? Guid.Empty;
    private Role CurrentRole => _currentUser.Role ?? Role.User;

    [HttpGet]
    public async Task<ActionResult<PagedResult<AppointmentDto>>> GetPaged([FromQuery] AppointmentFilter filter, CancellationToken ct)
    {
        var result = await _appointmentService.GetPagedAsync(filter, CurrentUserId, CurrentRole, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AppointmentDto>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _appointmentService.GetByIdAsync(id, CurrentUserId, CurrentRole, ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<AppointmentDto>> Create([FromBody] CreateAppointmentDto dto, CancellationToken ct)
    {
        var result = await _appointmentService.CreateAsync(dto, CurrentUserId, CurrentRole, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<AppointmentDto>> Update(Guid id, [FromBody] UpdateAppointmentDto dto, CancellationToken ct)
    {
        var result = await _appointmentService.UpdateAsync(id, dto, CurrentUserId, CurrentRole, ct);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken ct)
    {
        await _appointmentService.CancelAsync(id, CurrentUserId, CurrentRole, ct);
        return NoContent();
    }
}