using System;
using OskarClinic.Domain.Entities;
using OskarClinic.Domain.Enums;

namespace OskarClinic.Domain.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public Role Role { get; set; } = Role.User;
    public bool IsEmailConfirmed { get; set; }
    public string? EmailConfirmationToken { get; set; }

    public ICollection<Pet> Pets { get; set; } = new List<Pet>();
}
