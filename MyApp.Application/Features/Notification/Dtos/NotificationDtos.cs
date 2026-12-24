using MyApp.Application.Common.Models;

namespace MyApp.Application.Features.Notification.Dtos
{
    public class RegisterDeviceRequestDto
    {
        public string? FcmToken { get; set; }
        public string? Platform { get; set; } = "web";
    }

    public class NotificationResponseDto
    {
        public long Id { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Channel { get; set; } = "web";
        public string Category { get; set; } = "order";
        public string? ActionUrl { get; set; }
        public string? ReferenceId { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public int TotalRecords { get; set; }
    }
}
