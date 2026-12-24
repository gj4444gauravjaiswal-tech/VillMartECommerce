using System.ComponentModel.DataAnnotations;

namespace MyApp.Application.Features.Auth.Dtos
{
    /// <summary>Body for both /refresh-token and /logout.</summary>
    public class RefreshTokenDto
    {
        [Required(ErrorMessage = "Refresh token is required.")]
        public string RefreshToken { get; set; } = string.Empty;
    }
}