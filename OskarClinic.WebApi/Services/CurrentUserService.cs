using System.Security.Claims;
using OskarClinic.Application.Features.AuthInterfaces;
using OskarClinic.Domain.Enums;

namespace OskarClinic.WebApi.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public bool IsAuthenticated =>
        _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

    public Guid? UserId
    {
        get
        {
            var idValue = _httpContextAccessor.HttpContext?.User
                .FindFirstValue(ClaimTypes.NameIdentifier)
                ?? _httpContextAccessor.HttpContext?.User
                .FindFirstValue("sub");

            return Guid.TryParse(idValue, out var guid) ? guid : null;
        }
    }

    public Role? Role
    {
        get
        {
            var roleValue = _httpContextAccessor.HttpContext?.User
                .FindFirstValue(ClaimTypes.Role);

            return Enum.TryParse<Role>(roleValue, ignoreCase: true, out var role)
                ? role
                : null;
        }
    }
}