using MyApp.Application.Common.Models;
using MyApp.Application.Features.Product.Dtos;
using MyApp.Application.Features.Product.Interfaces;
using MyApp.Domain.Entities;

namespace MyApp.Application.Features.Product.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiResponse<object>> SaveAsync(
            SaveProductDto dto,
            string? imagePath,
            int? callerShopkeeperId,
            string callerRole,
            CancellationToken cancellationToken)
        {
            if (dto == null)
                throw new AppException("Product payload is required.", 400);

            if (string.IsNullOrWhiteSpace(dto.ProductTitle))
                throw new AppException("Product title is required.", 400);

            if (string.IsNullOrWhiteSpace(dto.ProductName))
                throw new AppException("Product name is required.", 400);

            if (dto.Price <= 0)
                throw new AppException("Product selling price must be greater than zero.", 400);

            if (dto.OldPrice.HasValue && dto.OldPrice.Value < dto.Price)
                throw new AppException("MRP (OldPrice) cannot be less than selling price.", 400);

            if (dto.StockQuantity < 0)
                throw new AppException("Stock quantity cannot be negative.", 400);

            if (!dto.Id.HasValue && !dto.ProductCatSec.HasValue && !dto.CatSectionPublicId.HasValue)
                throw new AppException("Category section is required.", 400);

            int? effectiveShopkeeperId = callerRole == "Shopkeeper"
                ? callerShopkeeperId
                : dto.ShopkeeperId ?? callerShopkeeperId;

            if (callerRole == "Shopkeeper" && (!effectiveShopkeeperId.HasValue || effectiveShopkeeperId <= 0))
                throw new AppException("Register your company / shopkeeper profile before adding products.", 403);

            var entity = new ProductEntity
            {
                Id = dto.Id,
                ShopkeeperId = effectiveShopkeeperId,
                ProductTitle = dto.ProductTitle.Trim(),
                ProductName = dto.ProductName.Trim(),
                ProductCatSec = dto.ProductCatSec,
                CatSectionPublicId = dto.CatSectionPublicId,
                ProductDesc = dto.ProductDesc?.Trim(),
                ProductImage = imagePath,
                Brand = dto.Brand?.Trim(),
                Unit = dto.Unit?.Trim(),
                Price = dto.Price,
                OldPrice = dto.OldPrice,
                StockQuantity = dto.StockQuantity,
                EtaMinutes = dto.EtaMinutes <= 0 ? 10 : dto.EtaMinutes,
                IsOrganic = dto.IsOrganic,
                IsBestSeller = dto.IsBestSeller,
                IsTrending = dto.IsTrending,
                HighlightsJson = dto.HighlightsJson
            };

            var result = await _repository.SaveAsync(entity, cancellationToken);
            if (!result.Success)
                throw new AppException(result.Message, 400);

            return ApiResponse<object>.Ok(
                new { id = result.Id, publicId = result.PublicId },
                result.Message);
        }

        public async Task<ApiResponse<PaginationResponseDto<ProductResponseDto>>> GetAsync(ProductQueryDto query, CancellationToken cancellationToken)
        {
            if (query.Id.HasValue && query.Id.Value != Guid.Empty)
            {
                var item = await _repository.GetByIdAsync(query.Id.Value, cancellationToken)
                    ?? throw new AppException("Product not found.", 404);

                return ApiResponse<PaginationResponseDto<ProductResponseDto>>.Ok(
                    PaginationResponseDto<ProductResponseDto>.Create(new List<ProductResponseDto> { item }, 1, 1, 1),
                    "Product fetched successfully.");
            }

            var rows = await _repository.GetAllAsync(query, cancellationToken);
            int total = rows.FirstOrDefault()?.TotalRecords ?? 0;

            return ApiResponse<PaginationResponseDto<ProductResponseDto>>.Ok(
                PaginationResponseDto<ProductResponseDto>.Create(rows, total, query.PageNumber, query.PageSize),
                "Products fetched successfully.");
        }

        public async Task<ApiResponse<object>> DeleteAsync(Guid id, int? callerShopkeeperId, string callerRole, CancellationToken cancellationToken)
        {
            if (id == Guid.Empty)
                throw new AppException("Product id is required for delete operation.", 400);

            var entity = new ProductEntity
            {
                Id = id,
                ShopkeeperId = callerRole == "Shopkeeper" ? callerShopkeeperId : null
            };

            var result = await _repository.DeleteAsync(entity, cancellationToken);
            if (!result.Success)
                throw new AppException(result.Message, 404);

            return ApiResponse<object>.Ok(new { id }, result.Message);
        }
    }
}
