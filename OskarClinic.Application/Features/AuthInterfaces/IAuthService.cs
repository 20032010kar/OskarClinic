using OskarClinic.Application.Features.Auth;

namespace OskarClinic.Application.AuthInterfaces;

public interface IAuthService
{
    Task RegisterAsync(RegisterDto dto, CancellationToken ct = default);
    Task ConfirmEmailAsync(string token, CancellationToken ct = default);
    Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken ct = default);
}