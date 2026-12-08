using System;
using OskarClinic.Domain.Enums;

namespace OskarClinic.Application.Features.AuthInterfaces;

public interface ICurrentUserService
{
    Guid? UserId { get; }
    Role? Role { get; }
    bool IsAuthenticated { get; }
}
