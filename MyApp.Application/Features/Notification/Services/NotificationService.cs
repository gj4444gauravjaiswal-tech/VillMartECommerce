using MyApp.Application.Common.Models;
using MyApp.Application.Features.Auth.Interfaces;
using MyApp.Application.Features.Notification.Dtos;
using MyApp.Application.Features.Notification.Interfaces;

namespace MyApp.Application.Features.Notification.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _repository;
        private readonly IAuthRepository _authRepository;

        public NotificationService(INotificationRepository repository, IAuthRepository authRepository)
        {
            _repository = repository;
            _authRepository = authRepository;
        }

        public async Task<ApiResponse<object>> RegisterDeviceAsync(int userId, RegisterDeviceRequestDto dto, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(dto.FcmToken))
                return ApiResponse<object>.Ok(new { }, "No FCM token provided.");

            await _authRepository.SaveDeviceTokenAsync(userId, dto.FcmToken.Trim(), dto.Platform ?? "Web");
            return ApiResponse<object>.Ok(new { registered = true }, "Device token registered.");
        }

        public async Task<ApiResponse<PaginationResponseDto<NotificationResponseDto>>> GetAllAsync(int userId, PaginationRequestDto query, CancellationToken cancellationToken)
        {
            var rows = await _repository.GetAllAsync(userId, query, cancellationToken);
            int total = rows.FirstOrDefault()?.TotalRecords ?? 0;

            return ApiResponse<PaginationResponseDto<NotificationResponseDto>>.Ok(
                PaginationResponseDto<NotificationResponseDto>.Create(rows, total, query.PageNumber, query.PageSize),
                "Notifications fetched successfully.");
        }

        public async Task<ApiResponse<object>> MarkReadAsync(int userId, long? id, CancellationToken cancellationToken)
        {
            await _repository.MarkReadAsync(userId, id, cancellationToken);
            return ApiResponse<object>.Ok(new { id }, "Notification marked as read.");
        }
    }
}
