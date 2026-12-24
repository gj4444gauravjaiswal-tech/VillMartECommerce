namespace MyApp.Application.Common.Models
{
    /// <summary>One place for the password rule, used by every DTO that sets a new password.</summary>
    public static class PasswordRules
    {
        public const string Pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,100}$";
        public const string Message =
            "Password must be 8-100 characters and contain an uppercase letter, a lowercase letter and a number.";
    }
}