using FluentAssertions;
using Moq;
using SecureNotes.Application.Auth;
using SecureNotes.Application.Common.Exceptions;
using SecureNotes.Application.Common.Interfaces;
using SecureNotes.Domain.Entities;

namespace SecureNotes.UnitTests;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<IJwtTokenService> _jwt = new();
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        _sut = new AuthService(_users.Object, _hasher.Object, _jwt.Object);
    }

    [Fact]
    public async Task RegisterAsync_WhenEmailExists_ThrowsConflict()
    {
        _users.Setup(x => x.EmailExistsAsync("jane@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var act = async () => await _sut.RegisterAsync(new RegisterRequest
        {
            Email = "Jane@Example.com",
            Password = "Password1",
            DisplayName = "Jane"
        });

        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task LoginAsync_WhenPasswordInvalid_ThrowsUnauthorized()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "jane@example.com",
            PasswordHash = "hash",
            DisplayName = "Jane",
            CreatedAtUtc = DateTime.UtcNow
        };

        _users.Setup(x => x.GetByEmailAsync("jane@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _hasher.Setup(x => x.Verify("bad", "hash")).Returns(false);

        var act = async () => await _sut.LoginAsync(new LoginRequest
        {
            Email = "jane@example.com",
            Password = "bad"
        });

        await act.Should().ThrowAsync<UnauthorizedAppException>()
            .WithMessage("Invalid email or password.");
    }

    [Fact]
    public async Task LoginAsync_WhenValid_ReturnsToken()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "jane@example.com",
            PasswordHash = "hash",
            DisplayName = "Jane",
            CreatedAtUtc = DateTime.UtcNow
        };

        _users.Setup(x => x.GetByEmailAsync("jane@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _hasher.Setup(x => x.Verify("Password1", "hash")).Returns(true);
        _jwt.Setup(x => x.CreateToken(user)).Returns("token-value");

        var result = await _sut.LoginAsync(new LoginRequest
        {
            Email = "jane@example.com",
            Password = "Password1"
        });

        result.AccessToken.Should().Be("token-value");
        result.Email.Should().Be("jane@example.com");
        result.DisplayName.Should().Be("Jane");
    }
}
