using MyApp.Application.Common.Models;
using MyApp.Application.Features.Product.Dtos;
using MyApp.Domain.Entities;

namespace MyApp.Application.Features.Product.Interfaces
{
    public interface IProductRepository
    {
        Task<SpActionResultDto> SaveAsync(ProductEntity entity, CancellationToken cancellationToken);
        Task<SpActionResultDto> DeleteAsync(ProductEntity entity, CancellationToken cancellationToken);
        Task<ProductResponseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<List<ProductResponseDto>> GetAllAsync(ProductQueryDto query, CancellationToken cancellationToken);
    }

    public interface IProductService
    {
        Task<ApiResponse<object>> SaveAsync(SaveProductDto dto, string? imagePath, int? callerShopkeeperId, string callerRole, CancellationToken cancellationToken);
        Task<ApiResponse<PaginationResponseDto<ProductResponseDto>>> GetAsync(ProductQueryDto query, CancellationToken cancellationToken);
        Task<ApiResponse<object>> DeleteAsync(Guid id, int? callerShopkeeperId, string callerRole, CancellationToken cancellationToken);
    }
}
