using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OskarClinic.Application.Features.AuthInterfaces;
using OskarClinic.Application.Features.TreatmentRooms;
using OskarClinic.Application.Interfaces;
using OskarClinic.Domain.Enums;

namespace OskarClinic.WebApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TreatmentRoomsController : ControllerBase
{
    private readonly ITreatmentRoomService _roomService;
    private readonly ICurrentUserService _currentUser;

    public TreatmentRoomsController(ITreatmentRoomService roomService, ICurrentUserService currentUser)
    {
        _roomService = roomService;
        _currentUser = currentUser;
    }

    private Role CurrentRole => _currentUser.Role ?? Role.User;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TreatmentRoomDto>>> GetAll(CancellationToken ct)
    {
        var result = await _roomService.GetAllAsync(ct);
        return Ok(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<TreatmentRoomDto>> Create([FromBody] CreateTreatmentRoomDto dto, CancellationToken ct)
    {
        var result = await _roomService.CreateAsync(dto, CurrentRole, ct);
        return Ok(result);
    }
}