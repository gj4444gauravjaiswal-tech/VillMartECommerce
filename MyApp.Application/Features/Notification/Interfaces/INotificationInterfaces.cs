using MyApp.Application.Common.Models;
using MyApp.Application.Features.Notification.Dtos;

namespace MyApp.Application.Features.Notification.Interfaces
{
    public interface INotificationRepository
    {
        Task InsertAsync(int userId, string title, string message, string channel, string category, string? actionUrl, string? referenceId, CancellationToken cancellationToken);
        Task<List<int>> BroadcastOfferAsync(string title, string message, string channel, string category, string? actionUrl, string? referenceId, CancellationToken cancellationToken);
        Task<List<NotificationResponseDto>> GetAllAsync(int userId, PaginationRequestDto query, CancellationToken cancellationToken);
        Task MarkReadAsync(int userId, long? id, CancellationToken cancellationToken);
    }

    public interface INotificationService
    {
        Task<ApiResponse<object>> RegisterDeviceAsync(int userId, RegisterDeviceRequestDto dto, CancellationToken cancellationToken);
        Task<ApiResponse<PaginationResponseDto<NotificationResponseDto>>> GetAllAsync(int userId, PaginationRequestDto query, CancellationToken cancellationToken);
        Task<ApiResponse<object>> MarkReadAsync(int userId, long? id, CancellationToken cancellationToken);
    }
}
