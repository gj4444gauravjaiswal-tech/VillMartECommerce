using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.Auth.Dtos;
using MyApp.Application.Features.Auth.Interfaces;
using MyApp.Application.Features.Notification.Interfaces;
using MyApp.Domain.Entities;

namespace MyApp.Application.Features.Auth.Services
{
    public class AuthService : IAuthService
    {
        private const string DummyHash = "600000.ehbzh95OW0oKZeqdKFQ+Cg==.uVLGwmiFh5ySSDh9uEEKUcwEjJYdtq6x0D/XyfuYKpw=";

        private readonly IAuthRepository _repository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;
        private readonly IEmailService _emailService;
        private readonly JwtSettings _jwtSettings;
        private readonly IPushNotificationService _pushNotificationService;
        private readonly INotificationRepository _notificationRepository;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IAuthRepository repository,
            IPasswordHasher passwordHasher,
            ITokenService tokenService,
            IEmailService emailService,
            IOptions<JwtSettings> jwtOptions,
            ILogger<AuthService> logger,
            IPushNotificationService pushNotificationService,
            INotificationRepository notificationRepository)
        {
            _repository = repository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
            _emailService = emailService;
            _jwtSettings = jwtOptions.Value;
            _logger = logger;
            _pushNotificationService = pushNotificationService;
            _notificationRepository = notificationRepository;
        }

        public async Task<AuthSpResponseDto> RegisterAsync(RegisterDto dto, string? path)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.FullName))
                    throw new AppException("Full name is required.", 400);
                if (string.IsNullOrWhiteSpace(dto.Email))
                    throw new AppException("Email is required.", 400);
                if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 6)
                    throw new AppException("Password must be at least 6 characters.", 400);
                if (!string.IsNullOrEmpty(dto.ConfirmPassword) && dto.Password != dto.ConfirmPassword)
                    throw new AppException("Password and confirm password do not match.", 400);

                var user = new UserEntity
                {
                    FullName = dto.FullName.Trim(),
                    Email = dto.Email.Trim(),
                    PasswordHash = _passwordHasher.Hash(dto.Password),
                    UserProfile = path,
                    PhoneNumber = dto.PhoneNumber?.Trim(),
                    RoleName = dto.RoleName?.Trim(),
                    DeviceToken = dto.DeviceToken
                };

                var result = await _repository.RegisterAsync(user);

                if (!result.Success)
                    throw new AppException(result.Message, 409);

                _logger.LogInformation("New user registered. UserId: {UserId}", result.Id);

                try
                {
                    await _emailService.SendEmailAsync(
                        user.Email,
                        "Welcome to VillageMart — Registration Successful",
                        "Auth/RegistrationEmail.html",
                        new
                        {
                            Name = user.FullName,
                            Email = user.Email,
                            Password = "Protected (chosen by you)"
                        });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Registration email could not be sent. UserId: {UserId}", result.Id);
                }

                if (result.Id.HasValue)
                {
                    await SendUserSecurityOrWelcomeNotificationAsync(
                        result.Id.Value,
                        "Welcome to VillageMart!",
                        $"Hi {user.FullName}, your VillageMart account is ready. Enjoy free delivery above ₹149!",
                        "registration_success",
                        "/",
                        dto.DeviceToken);
                }

                return result;
            }
            catch (Exception ex) when (ex is not AppException)
            {
                _logger.LogError(ex, "Unexpected error while registering a user");
                throw;
            }
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto, string? ipAddress)
        {
            try
            {
                var user = await _repository.GetUserByEmailAsync(dto.Email.Trim());

                if (user == null)
                {
                    _passwordHasher.Verify(dto.Password, DummyHash);
                    throw new AppException("Invalid email or password.", 401);
                }

                if (user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTime.UtcNow)
                {
                    int minutes = (int)Math.Ceiling((user.LockoutEnd.Value - DateTime.UtcNow).TotalMinutes);
                    _logger.LogWarning("Login blocked, account locked. UserId: {UserId}", user.Id);
                    throw new AppException($"Account is locked. Try again in {minutes} minute(s).", 429);
                }

                if (!_passwordHasher.Verify(dto.Password, user.PasswordHash))
                {
                    await _repository.RecordLoginFailureAsync(user.Id);
                    _logger.LogWarning("Wrong password. UserId: {UserId}", user.Id);
                    throw new AppException("Invalid email or password.", 401);
                }

                await _repository.RecordLoginSuccessAsync(user.Id);

                return await IssueTokensAsync(user, ipAddress);
            }
            catch (Exception ex) when (ex is not AppException)
            {
                _logger.LogError(ex, "Unexpected error during login");
                throw;
            }
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken, string? ipAddress)
        {
            try
            {
                string oldHash = _tokenService.HashToken(refreshToken);
                var record = await _repository.GetRefreshTokenAsync(oldHash);

                if (record == null)
                    throw new AppException("Invalid refresh token.", 401);

                if (record.RevokedAt != null)
                {
                    await _repository.RevokeAllUserTokensAsync(record.UserId);
                    _logger.LogWarning("Refresh token reuse detected. UserId: {UserId}", record.UserId);
                    throw new AppException("Session is no longer valid. Please login again.", 401);
                }

                if (record.ExpiresAt <= DateTime.UtcNow)
                    throw new AppException("Session expired. Please login again.", 401);

                var user = await _repository.GetUserByIdAsync(record.UserId)
                    ?? throw new AppException("User account no longer active.", 401);

                var response = await IssueTokensAsync(user, ipAddress);

                await _repository.RevokeRefreshTokenAsync(oldHash, _tokenService.HashToken(response.RefreshToken));

                return response;
            }
            catch (Exception ex) when (ex is not AppException)
            {
                _logger.LogError(ex, "Unexpected error while refreshing a token");
                throw;
            }
        }

        public async Task LogoutAsync(string refreshToken)
        {
            try
            {
                await _repository.RevokeRefreshTokenAsync(_tokenService.HashToken(refreshToken), null);
            }
            catch (Exception ex) when (ex is not AppException)
            {
                _logger.LogError(ex, "Unexpected error during logout");
                throw;
            }
        }

        public async Task ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            try
            {
                var user = await _repository.GetUserByEmailAsync(dto.Email.Trim());

                if (user == null)
                    return;

                string token = _tokenService.GenerateSecureToken();
                DateTime expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.PasswordResetMinutes);

                var result = await _repository.CreatePasswordResetAsync(
                    user.Email, _tokenService.HashToken(token), expiresAt);

                if (!result.Success)
                    return;

                try
                {
                    await _emailService.SendPasswordResetAsync(user.Email, user.FullName, token);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Could not send password reset mail. UserId: {UserId}", user.Id);
                }
            }
            catch (Exception ex) when (ex is not AppException)
            {
                _logger.LogError(ex, "Unexpected error during forgot password");
                throw;
            }
        }

        public async Task ResetPasswordAsync(ResetPasswordDto dto)
        {
            try
            {
                string newHash = _passwordHasher.Hash(dto.NewPassword);

                var result = await _repository.ResetPasswordAsync(_tokenService.HashToken(dto.Token), newHash);

                if (!result.Success)
                    throw new AppException(result.Message, 400);

                _logger.LogInformation("Password reset completed. UserId: {UserId}", result.Id);

                if (result.Id.HasValue)
                {
                    await SendUserSecurityOrWelcomeNotificationAsync(
                        result.Id.Value,
                        "Password Reset Successful",
                        "Your VillageMart account password was just reset. If this wasn't you, contact support immediately.",
                        "password_reset",
                        "/user/settings",
                        null);
                }
            }
            catch (Exception ex) when (ex is not AppException)
            {
                _logger.LogError(ex, "Unexpected error during reset password");
                throw;
            }
        }

        public async Task ChangePasswordAsync(int userId, ChangePasswordDto dto)
        {
            try
            {
                var user = await _repository.GetUserByIdAsync(userId);

                if (user == null)
                    throw new AppException("User not found.", 401);

                if (!_passwordHasher.Verify(dto.CurrentPassword, user.PasswordHash))
                {
                    await _repository.RecordLoginFailureAsync(userId);
                    throw new AppException("Current password is incorrect.", 400);
                }

                if (dto.CurrentPassword == dto.NewPassword)
                    throw new AppException("New password must be different from the current password.", 400);

                var result = await _repository.UpdatePasswordAsync(userId, _passwordHasher.Hash(dto.NewPassword));

                if (!result.Success)
                    throw new AppException(result.Message, 400);

                _logger.LogInformation("Password changed. UserId: {UserId}", userId);

                await SendUserSecurityOrWelcomeNotificationAsync(
                    userId,
                    "Password Changed",
                    "Your VillageMart account password was updated successfully.",
                    "password_changed",
                    "/user/settings",
                    null);
            }
            catch (Exception ex) when (ex is not AppException)
            {
                _logger.LogError(ex, "Unexpected error during change password");
                throw;
            }
        }

        public async Task<AuthUserInfoDto> GetCurrentUserAsync(int userId)
        {
            var user = await _repository.GetUserByIdAsync(userId)
                ?? throw new AppException("User not found.", 404);

            return MapToUserInfo(user);
        }

        public async Task<AuthUserInfoDto> UpdateProfileAsync(int userId, UpdateProfileDto dto, string? path)
        {
            if (string.IsNullOrWhiteSpace(dto.FullName))
                throw new AppException("Full name is required.", 400);

            var res = await _repository.UpdateProfileAsync(userId, dto.FullName.Trim(), dto.PhoneNumber?.Trim(), path);
            if (!res.Success)
                throw new AppException(res.Message, 400);

            return await GetCurrentUserAsync(userId);
        }

        private async Task SendUserSecurityOrWelcomeNotificationAsync(
            int userId,
            string title,
            string body,
            string type,
            string actionUrl,
            string? explicitDeviceToken)
        {
            try
            {
                await _notificationRepository.InsertAsync(
                    userId, title, body, "web", "security", actionUrl, userId.ToString(), CancellationToken.None);

                var push = new PushNotification(
                    Title: title,
                    Body: body,
                    Data: new Dictionary<string, string>
                    {
                        ["type"] = type,
                        ["link"] = actionUrl,
                        ["userId"] = userId.ToString()
                    });

                if (!string.IsNullOrWhiteSpace(explicitDeviceToken))
                    await _pushNotificationService.SendAsync(explicitDeviceToken, push);

                await _pushNotificationService.SendToUserAsync(userId, push);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Notification could not be delivered for UserId: {UserId}", userId);
            }
        }

        private async Task<AuthResponseDto> IssueTokensAsync(AuthUserDto user, string? ipAddress)
        {
            var (accessToken, accessExpiresAt) = _tokenService.GenerateAccessToken(user.Id, user.Email, user.FullName, user.RoleName);

            string refreshToken = _tokenService.GenerateSecureToken();
            DateTime refreshExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenDays);

            await _repository.SaveRefreshTokenAsync(
                user.Id, _tokenService.HashToken(refreshToken), refreshExpiresAt, ipAddress);

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                AccessTokenExpiresAt = accessExpiresAt,
                RefreshToken = refreshToken,
                User = MapToUserInfo(user)
            };
        }

        private static AuthUserInfoDto MapToUserInfo(AuthUserDto user) => new()
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            UserProfile = user.UserProfile,
            Role = user.RoleName,
            ShopkeeperId = user.ShopkeeperId,
            ShopkeeperPublicId = user.ShopkeeperPublicId,
            ShopkeeperApprovalStatus = user.ShopkeeperApprovalStatus
        };
    }
}
