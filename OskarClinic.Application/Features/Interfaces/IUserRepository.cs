using System;
using OskarClinic.Domain.Entities;
namespace OskarClinic.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id,CancellationToken ct = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<User?> GetByConfirmationTokenAsync(string token, CancellationToken ct = default);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);
    Task UpdateAsync(User user, CancellationToken ct = default);
}
