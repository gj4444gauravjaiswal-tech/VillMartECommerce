using MyApp.Application.Common.Models;
using MyApp.Application.Features.Order.Dtos;
using MyApp.Domain.Entities;

namespace MyApp.Application.Features.Order.Interfaces
{
    public interface IOrderRepository
    {
        Task<SpActionResultDto> CreateOrderAsync(OrderEntity entity, CancellationToken cancellationToken);
        Task<SpActionResultDto> UpdateOrderStatusAsync(OrderStatusUpdateEntity entity, CancellationToken cancellationToken);
        Task<OrderResponseDto?> GetByIdAsync(Guid? publicId, int? orderId, CancellationToken cancellationToken);
        Task<List<OrderResponseDto>> GetAllAsync(OrderQueryDto query, CancellationToken cancellationToken);
        Task<List<OrderItemDto>> GetOrderItemsAsync(int orderId, CancellationToken cancellationToken);
        Task<List<OrderStatusHistoryDto>> GetOrderStatusHistoryAsync(int orderId, CancellationToken cancellationToken);
    }

    public interface IOrderService
    {
        Task<ApiResponse<object>> SaveAsync(SaveOrderDto dto, int callerUserId, string callerRole, CancellationToken cancellationToken);
        Task<ApiResponse<PaginationResponseDto<OrderResponseDto>>> GetAsync(OrderQueryDto query, int callerUserId, string callerRole, int? callerShopkeeperId, CancellationToken cancellationToken);
        Task<ApiResponse<object>> CancelAsync(Guid publicId, int callerUserId, string callerRole, CancellationToken cancellationToken);
    }
}
