using MyApp.Application.Common.Models;
using MyApp.Application.Features.Coupon.Dtos;
using MyApp.Domain.Entities;

namespace MyApp.Application.Features.Coupon.Interfaces
{
    public interface ICouponRepository
    {
        Task<SpActionResultDto> SaveAsync(CouponEntity entity, CancellationToken cancellationToken);
        Task<SpActionResultDto> DeleteAsync(CouponEntity entity, CancellationToken cancellationToken);
        Task<CouponResponseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<List<CouponResponseDto>> GetAllAsync(CouponQueryDto query, CancellationToken cancellationToken);
        Task<CouponResponseDto?> ValidateCodeAsync(string code, CancellationToken cancellationToken);
    }

    public interface ICouponService
    {
        Task<ApiResponse<object>> SaveAsync(SaveCouponDto dto, int? callerShopkeeperId, string callerRole, CancellationToken cancellationToken);
        Task<ApiResponse<PaginationResponseDto<CouponResponseDto>>> GetAsync(CouponQueryDto query, CancellationToken cancellationToken);
        Task<ApiResponse<object>> ValidateAsync(string code, decimal subtotal, CancellationToken cancellationToken);
        Task<ApiResponse<object>> DeleteAsync(Guid id, CancellationToken cancellationToken);
    }
}
