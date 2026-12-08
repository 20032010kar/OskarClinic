using FluentValidation;
using OskarClinic.Application.Features.Auth;
using OskarClinic.Application.Features.AuthInterfaces;
using OskarClinic.Application.Interfaces;
using OskarClinic.Domain.Entities;
using OskarClinic.Domain.Enums;
using OskarClinic.Application.AuthInterfaces;

namespace OskarClinic.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IEmailService _emailService;
    private readonly IValidator<RegisterDto> _registerValidator;
    private readonly IValidator<LoginDto> _loginValidator;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        IEmailService emailService,
        IValidator<RegisterDto> registerValidator,
        IValidator<LoginDto> loginValidator)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _emailService = emailService;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
    }

    public async Task RegisterAsync(RegisterDto dto, CancellationToken ct = default)
    {
        await _registerValidator.ValidateAndThrowAsync(dto, ct);

        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        var existing = await _userRepository.GetByEmailAsync(normalizedEmail, ct);
        if (existing is not null)
        {
            throw new InvalidOperationException("User with this email already exists.");
        }

        var confirmationToken = Guid.NewGuid().ToString("N");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = normalizedEmail,
            PasswordHash = _passwordHasher.Hash(dto.Password),
            Role = Role.User,
            IsEmailConfirmed = false,
            EmailConfirmationToken = confirmationToken
        };

        await _userRepository.AddAsync(user, ct);

        await _emailService.SendAsync(
            user.Email,
            "Confirm your OskarClinic account",
            $"<p>Your confirmation token: <b>{confirmationToken}</b></p>",
            ct);
    }

    public async Task ConfirmEmailAsync(string token, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new ArgumentException("Confirmation token is required.", nameof(token));
        }

        var user = await _userRepository.GetByConfirmationTokenAsync(token.Trim(), ct)
            ?? throw new KeyNotFoundException("Invalid confirmation token.");

        user.IsEmailConfirmed = true;
        user.EmailConfirmationToken = null;

        await _userRepository.UpdateAsync(user, ct);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken ct = default)
    {
        await _loginValidator.ValidateAndThrowAsync(dto, ct);

        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(normalizedEmail, ct)
            ?? throw new UnauthorizedAccessException("Invalid email or password.");

        if (!_passwordHasher.Verify(dto.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        if (!user.IsEmailConfirmed)
        {
            throw new UnauthorizedAccessException("Please confirm your email before logging in.");
        }

        var token = _jwtTokenService.GenerateToken(user);

        return new AuthResponseDto
        {
            UserId = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            Role = user.Role,
            Token = token
        };
    }
}