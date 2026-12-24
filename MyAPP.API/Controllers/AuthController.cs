using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client.Extensions.Msal;
using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.Auth.Dtos;
using MyApp.Application.Features.Auth.Interfaces;

namespace MyAPP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IFileStorageService _storage;
        public AuthController(IAuthService authService, IFileStorageService storage)
        {
            _authService = authService;
            _storage = storage;
        }

        // ---------------- public endpoints (no token needed) ----------------

        [HttpPost("register")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Register([FromForm] RegisterDto dto,IFormFile? photo,CancellationToken cancellationToken)
        {
            string? path = null;
            if (photo != null && photo.Length > 0)
            {
                var paths = await _storage.SaveFilesAsync(new[] { photo },cancellationToken);
                path = paths[0];
            }

            var result = await _authService.RegisterAsync(dto, path);
            return Ok(ApiResponse<AuthSpResponseDto>.Ok(result,"Registration successful."));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto, GetIpAddress());
            return Ok(ApiResponse<AuthResponseDto>.Ok(result, "Login successful."));
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDto dto)
        {
            var result = await _authService.RefreshTokenAsync(dto.RefreshToken, GetIpAddress());
            return Ok(ApiResponse<AuthResponseDto>.Ok(result, "Token refreshed."));
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] RefreshTokenDto dto)
        {
            await _authService.LogoutAsync(dto.RefreshToken);
            return Ok(ApiResponse<object>.Ok(new { }, "Logged out successfully."));
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            await _authService.ForgotPasswordAsync(dto);

            // Same message for every email, registered or not.
            return Ok(ApiResponse<object>.Ok(new { },"If an account with this email exists, a password reset link has been sent."));
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            await _authService.ResetPasswordAsync(dto);
            return Ok(ApiResponse<object>.Ok(new { }, "Password reset successfully. Please login."));
        }

        // ---------------- protected endpoints (valid access token needed) ----------------

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var result = await _authService.GetCurrentUserAsync(GetUserId());
            return Ok(ApiResponse<AuthUserInfoDto>.Ok(result, "User profile fetched."));
        }

        [Authorize]
        [HttpPut("profile")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateProfile([FromForm] UpdateProfileDto dto, IFormFile? photo, CancellationToken cancellationToken)
        {
            string? path = null;
            if (photo != null && photo.Length > 0)
            {
                var paths = await _storage.SaveFilesAsync(new[] { photo }, cancellationToken);
                path = paths[0];
            }

            var result = await _authService.UpdateProfileAsync(GetUserId(), dto, path);
            return Ok(ApiResponse<AuthUserInfoDto>.Ok(result, "Profile updated successfully."));
        }

        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            await _authService.ChangePasswordAsync(GetUserId(), dto);
            return Ok(ApiResponse<object>.Ok(new { }, "Password changed successfully. Please login again."));
        }

        // ---------------- helpers ----------------

        private int GetUserId()
        {
            // "sub" is the claim in which TokenService stored the user's Id.
            string? value = User.FindFirst("sub")?.Value;

            if (!int.TryParse(value, out int userId))
                throw new AppException("Invalid token.", 401);

            return userId;
        }

        private string? GetIpAddress()
        {
            return HttpContext.Connection.RemoteIpAddress?.ToString();
        }
    }
}