using System.ComponentModel.DataAnnotations;

namespace MyApp.Application.Features.Auth.Dtos
{
    public class ForgotPasswordDto
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Email is not valid.")]
        public string Email { get; set; } = string.Empty;
    }
}