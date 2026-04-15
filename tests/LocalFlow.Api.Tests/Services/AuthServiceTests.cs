using LocalFlow.Api.Common;
using LocalFlow.Api.DTOs;
using LocalFlow.Api.Entities;
using LocalFlow.Api.Interfaces;
using LocalFlow.Api.Services;
using LocalFlow.Api.Tests.Support;
using Moq;

namespace LocalFlow.Api.Tests.Services;

public class AuthServiceTests
{
    [Fact]
    public async Task RegisterAsync_creates_visitor_and_returns_auth_response()
    {
        await using var db = InMemoryDatabase.CreateContext();
        var jwt = new Mock<IJwtTokenService>();
        jwt.Setup(j => j.GenerateToken(It.IsAny<User>())).Returns((User u) => $"jwt-{u.Id:N}");
        var hasher = new PasswordHasher();
        var clock = new Mock<IDateTimeProvider>();
        var now = new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc);
        clock.Setup(c => c.UtcNow).Returns(now);

        var sut = new AuthService(db, jwt.Object, hasher, clock.Object);

        var result = await sut.RegisterAsync(new RegisterRequest("new@example.com", "Secret123!"));

        Assert.Equal("new@example.com", result.Email);
        Assert.Equal(UserRole.Visitor.ToString(), result.Role);
        Assert.StartsWith("jwt-", result.Token);
        var saved = await db.Users.SingleAsync(u => u.Email == "new@example.com");
        Assert.True(hasher.Verify("Secret123!", saved.PasswordHash));
        Assert.Equal(now, saved.CreatedAt);
        jwt.Verify(j => j.GenerateToken(It.Is<User>(u => u.Email == "new@example.com")), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_throws_when_email_exists()
    {
        await using var db = InMemoryDatabase.CreateContext();
        db.Users.Add(new User
        {
            Id = Guid.NewGuid(),
            Email = "dup@example.com",
            PasswordHash = "x",
            Role = UserRole.Visitor,
            CreatedAt = DateTime.UtcNow,
        });
        await db.SaveChangesAsync();

        var jwt = new Mock<IJwtTokenService>();
        var sut = new AuthService(db, jwt.Object, new PasswordHasher(), Mock.Of<IDateTimeProvider>(c => c.UtcNow == DateTime.UtcNow));

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            sut.RegisterAsync(new RegisterRequest("dup@example.com", "AnyPassword1!")));

        Assert.Contains("already exists", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task LoginAsync_returns_token_when_credentials_valid()
    {
        await using var db = InMemoryDatabase.CreateContext();
        var hasher = new PasswordHasher();
        db.Users.Add(new User
        {
            Id = Guid.NewGuid(),
            Email = "login@example.com",
            PasswordHash = hasher.Hash("GoodPass1!"),
            Role = UserRole.Admin,
            CreatedAt = DateTime.UtcNow,
        });
        await db.SaveChangesAsync();

        var jwt = new Mock<IJwtTokenService>();
        jwt.Setup(j => j.GenerateToken(It.IsAny<User>())).Returns("token-ok");

        var sut = new AuthService(db, jwt.Object, hasher, Mock.Of<IDateTimeProvider>());

        var result = await sut.LoginAsync(new LoginRequest("login@example.com", "GoodPass1!"));

        Assert.Equal("login@example.com", result.Email);
        Assert.Equal("token-ok", result.Token);
    }

    [Fact]
    public async Task LoginAsync_throws_when_password_invalid()
    {
        await using var db = InMemoryDatabase.CreateContext();
        var hasher = new PasswordHasher();
        db.Users.Add(new User
        {
            Id = Guid.NewGuid(),
            Email = "x@example.com",
            PasswordHash = hasher.Hash("Right1!"),
            Role = UserRole.Visitor,
            CreatedAt = DateTime.UtcNow,
        });
        await db.SaveChangesAsync();

        var sut = new AuthService(db, Mock.Of<IJwtTokenService>(), hasher, Mock.Of<IDateTimeProvider>());

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            sut.LoginAsync(new LoginRequest("x@example.com", "Wrong1!")));
    }
}
