using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.Auth.Dtos;
using MyApp.Application.Features.Auth.Interfaces;
using MyApp.Application.Features.Auth.Services;
using MyApp.Application.Features.Notification.Interfaces;
using MyApp.Domain.Entities;
using Xunit;

namespace MyApp.Tests;

public class AuthServiceTests
{
    private readonly Mock<IAuthRepository> _repo = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<ITokenService> _tokens = new();
    private readonly Mock<IEmailService> _email = new();
    private readonly Mock<IPushNotificationService> _push = new();
    private readonly Mock<INotificationRepository> _notifRepo = new();
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _hasher.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashed-secret");
        _tokens.Setup(t => t.HashToken(It.IsAny<string>())).Returns("hashed-token");
        _service = new AuthService(
            _repo.Object,
            _hasher.Object,
            _tokens.Object,
            _email.Object,
            Options.Create(new JwtSettings
            {
                Issuer = "VillageMart",
                Audience = "VillageMart.React",
                SecretKey = "MyApp_Development_SecretKey_2026_MustBeAtLeast32Characters",
                AccessTokenMinutes = 15,
                RefreshTokenDays = 7,
                PasswordResetMinutes = 15
            }),
            Mock.Of<ILogger<AuthService>>(),
            _push.Object,
            _notifRepo.Object);
    }

    [Fact]
    public async Task RegisterAsync_SendsWelcomeNotificationAndEmail()
    {
        _repo.Setup(r => r.RegisterAsync(It.IsAny<UserEntity>()))
            .ReturnsAsync(new AuthSpResponseDto { Success = true, Message = "Registration successful.", Id = 42 });

        var dto = new RegisterDto
        {
            FullName = "Aarav Sharma",
            Email = "aarav@villagemart.in",
            Password = "Password@123",
            ConfirmPassword = "Password@123",
            DeviceToken = "fcm-token-123"
        };

        var result = await _service.RegisterAsync(dto, null);

        Assert.True(result.Success);
        Assert.Equal(42, result.Id);
        _notifRepo.Verify(n => n.InsertAsync(42, It.IsAny<string>(), It.IsAny<string>(), "web", "security", "/", "42", It.IsAny<CancellationToken>()), Times.Once);
        _push.Verify(p => p.SendAsync("fcm-token-123", It.Is<PushNotification>(m => m.Title.Contains("VillageMart")), It.IsAny<CancellationToken>()), Times.Once);
        _email.Verify(e => e.SendEmailAsync("aarav@villagemart.in", It.IsAny<string>(), "Auth/RegistrationEmail.html", It.IsAny<object>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ChangePasswordAsync_SendsSecurityNotificationToUserDevices()
    {
        _repo.Setup(r => r.GetUserByIdAsync(10)).ReturnsAsync(new AuthUserDto
        {
            Id = 10,
            FullName = "Meera",
            Email = "meera@villagemart.in",
            PasswordHash = "old-hash",
            RoleName = "User"
        });
        _hasher.Setup(h => h.Verify("OldPass@1", "old-hash")).Returns(true);
        _repo.Setup(r => r.UpdatePasswordAsync(10, "hashed-secret"))
            .ReturnsAsync(new AuthSpResponseDto { Success = true, Message = "Password updated.", Id = 10 });

        await _service.ChangePasswordAsync(10, new ChangePasswordDto
        {
            CurrentPassword = "OldPass@1",
            NewPassword = "NewPass@2",
            ConfirmPassword = "NewPass@2"
        });

        _notifRepo.Verify(n => n.InsertAsync(10, "Password Changed", It.IsAny<string>(), "web", "security", "/user/settings", "10", It.IsAny<CancellationToken>()), Times.Once);
        _push.Verify(p => p.SendToUserAsync(10, It.Is<PushNotification>(m => m.Title == "Password Changed"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ResetPasswordAsync_SendsSecurityNotificationToUserDevices()
    {
        _repo.Setup(r => r.ResetPasswordAsync("hashed-token", "hashed-secret"))
            .ReturnsAsync(new AuthSpResponseDto { Success = true, Message = "Password reset successfully.", Id = 15 });

        await _service.ResetPasswordAsync(new ResetPasswordDto
        {
            Token = "plain-reset-token",
            NewPassword = "NewPass@9",
            ConfirmPassword = "NewPass@9"
        });

        _notifRepo.Verify(n => n.InsertAsync(15, "Password Reset Successful", It.IsAny<string>(), "web", "security", "/user/settings", "15", It.IsAny<CancellationToken>()), Times.Once);
        _push.Verify(p => p.SendToUserAsync(15, It.Is<PushNotification>(m => m.Title == "Password Reset Successful"), It.IsAny<CancellationToken>()), Times.Once);
    }
}
