using OskarClinic.Domain.Entities;

namespace OskarClinic.Application.AuthInterfaces;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}