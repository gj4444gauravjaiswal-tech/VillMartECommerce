using MyApp.Application.Common.Models;
using MyApp.Application.Features.Shopkeeper.Dtos;
using MyApp.Domain.Entities;

namespace MyApp.Application.Features.Shopkeeper.Interfaces
{
    public interface IShopkeeperRepository
    {
        Task<SpActionResultDto> SaveAsync(ShopkeeperEntity entity, CancellationToken cancellationToken);
        Task<SpActionResultDto> UpdateApprovalAsync(ShopkeeperEntity entity, CancellationToken cancellationToken);
        Task<SpActionResultDto> DeleteAsync(ShopkeeperEntity entity, CancellationToken cancellationToken);
        Task<ShopkeeperResponseDto?> GetByIdOrUserAsync(Guid? id, int? userId, CancellationToken cancellationToken);
        Task<List<ShopkeeperResponseDto>> GetAllAsync(ShopkeeperQueryDto query, CancellationToken cancellationToken);
        Task<ShopkeeperDashboardDto> GetDashboardAsync(int shopkeeperId, CancellationToken cancellationToken);
        Task<List<ShopkeeperCustomerDto>> GetCustomersAsync(int shopkeeperId, PaginationRequestDto query, CancellationToken cancellationToken);
    }

    public interface IShopkeeperService
    {
        Task<ApiResponse<object>> SaveAsync(SaveShopkeeperDto dto, int userId, string? logoUrl, string? bannerUrl, CancellationToken cancellationToken);
        Task<ApiResponse<object>> UpdateApprovalAsync(ShopkeeperApprovalDto dto, int adminUserId, CancellationToken cancellationToken);
        Task<ApiResponse<PaginationResponseDto<ShopkeeperResponseDto>>> GetAsync(ShopkeeperQueryDto query, CancellationToken cancellationToken);
        Task<ApiResponse<ShopkeeperResponseDto>> GetMyShopAsync(int userId, CancellationToken cancellationToken);
        Task<ApiResponse<ShopkeeperDashboardDto>> GetDashboardAsync(int shopkeeperId, CancellationToken cancellationToken);
        Task<ApiResponse<PaginationResponseDto<ShopkeeperCustomerDto>>> GetCustomersAsync(int shopkeeperId, PaginationRequestDto query, CancellationToken cancellationToken);
        Task<ApiResponse<object>> DeleteAsync(Guid id, CancellationToken cancellationToken);
    }
}
