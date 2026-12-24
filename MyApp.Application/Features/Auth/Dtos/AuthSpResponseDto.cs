namespace MyApp.Application.Features.Auth.Dtos
{
    /// <summary>Shape returned by the write actions of sp_ManageAuth: Success, Message, Id.</summary>
    public class AuthSpResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int? Id { get; set; }
    }
}