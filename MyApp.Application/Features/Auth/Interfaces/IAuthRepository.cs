using MyApp.Application.Features.Auth.Dtos;
using MyApp.Domain.Entities;

namespace MyApp.Application.Features.Auth.Interfaces
{
    public interface IAuthRepository
    {
        Task<AuthSpResponseDto> RegisterAsync(UserEntity user);

        Task<AuthSpResponseDto> SaveDeviceTokenAsync(int userId, string deviceToken, string platform);

        Task<IReadOnlyList<DeviceTokenDto>> GetDeviceTokensAsync(int userId);

        Task DeactivateDeviceTokenAsync(string deviceToken);

        Task RecordLoginFailureAsync(int userId);

        Task RecordLoginSuccessAsync(int userId);

        Task SaveRefreshTokenAsync(int userId, string tokenHash, DateTime expiresAt, string? ipAddress);

        Task<bool> RevokeRefreshTokenAsync(string tokenHash, string? newTokenHash);

        Task RevokeAllUserTokensAsync(int userId);

        Task<AuthUserDto?> GetUserByEmailAsync(string email);

        Task<AuthUserDto?> GetUserByIdAsync(int id);

        Task<RefreshTokenRecordDto?> GetRefreshTokenAsync(string tokenHash);

        Task<AuthSpResponseDto> CreatePasswordResetAsync(string email, string tokenHash, DateTime expiresAt);

        Task<AuthSpResponseDto> ResetPasswordAsync(string tokenHash, string newPasswordHash);

        Task<AuthSpResponseDto> UpdatePasswordAsync(int userId, string newPasswordHash);

        Task<AuthSpResponseDto> UpdateProfileAsync(int userId, string fullName, string? phoneNumber, string? userProfile);
    }
}