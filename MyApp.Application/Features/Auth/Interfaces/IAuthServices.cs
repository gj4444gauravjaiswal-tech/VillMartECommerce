using MyApp.Application.Features.Auth.Dtos;

namespace MyApp.Application.Features.Auth.Interfaces
{
    public interface IAuthService
    {
        Task<AuthSpResponseDto> RegisterAsync(RegisterDto dto, string? path);
        Task<AuthResponseDto> LoginAsync(LoginDto dto, string? ipAddress);
        Task<AuthResponseDto> RefreshTokenAsync(string refreshToken, string? ipAddress);
        Task LogoutAsync(string refreshToken);
        Task ForgotPasswordAsync(ForgotPasswordDto dto);
        Task ResetPasswordAsync(ResetPasswordDto dto);
        Task ChangePasswordAsync(int userId, ChangePasswordDto dto);
        Task<AuthUserInfoDto> GetCurrentUserAsync(int userId);
        Task<AuthUserInfoDto> UpdateProfileAsync(int userId, UpdateProfileDto dto, string? path);
    }
}
