using System;

namespace OskarClinic.Application.Features.AuthInterfaces;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
}
