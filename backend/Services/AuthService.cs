using LocalFlow.Api.Data;
using LocalFlow.Api.DTOs;
using LocalFlow.Api.Entities;
using LocalFlow.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LocalFlow.Api.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IDateTimeProvider _dateTime;

    public AuthService(
        AppDbContext db,
        IJwtTokenService jwtTokenService,
        IPasswordHasher passwordHasher,
        IDateTimeProvider dateTime)
    {
        _db = db;
        _jwtTokenService = jwtTokenService;
        _passwordHasher = passwordHasher;
        _dateTime = dateTime;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var exists = await _db.Users.AnyAsync(u => u.Email == request.Email);
        if (exists)
            throw new InvalidOperationException("A user with this email already exists.");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            PasswordHash = _passwordHasher.Hash(request.Password),
            Role = UserRole.Visitor,
            CreatedAt = _dateTime.UtcNow
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var token = _jwtTokenService.GenerateToken(user);
        return new AuthResponse(token, user.Email, user.Role.ToString());
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password.");

        var token = _jwtTokenService.GenerateToken(user);
        return new AuthResponse(token, user.Email, user.Role.ToString());
    }
}
