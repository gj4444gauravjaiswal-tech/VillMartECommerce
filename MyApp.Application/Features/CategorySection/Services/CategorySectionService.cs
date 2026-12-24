using MyApp.Application.Common.Models;
using MyApp.Application.Features.CategorySection.Dtos;
using MyApp.Application.Features.CategorySection.Interfaces;
using MyApp.Domain.Entities;

namespace MyApp.Application.Features.CategorySection.Services
{
    public class CategorySectionService : ICategorySectionService
    {
        private readonly ICategorySectionRepository _repository;

        public CategorySectionService(ICategorySectionRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiResponse<object>> SaveAsync(SaveCategorySectionDto dto, string? imagePath, CancellationToken cancellationToken)
        {
            if (dto == null)
                throw new AppException("Category section payload is required.", 400);

            if (string.IsNullOrWhiteSpace(dto.CatSectionTitle))
                throw new AppException("Category section title is required.", 400);

            if (!dto.Id.HasValue && !dto.CatId.HasValue && !dto.CategoryPublicId.HasValue)
                throw new AppException("Category ID is required.", 400);

            var entity = new CategorySectionEntity
            {
                Id = dto.Id,
                CatSectionTitle = dto.CatSectionTitle.Trim(),
                CatSectionName = dto.CatSectionName?.Trim(),
                CatId = dto.CatId,
                CategoryPublicId = dto.CategoryPublicId,
                CatSectionImage = imagePath,
                DisplayOrder = dto.DisplayOrder
            };

            var spResult = await _repository.SaveAsync(entity, cancellationToken);
            if (!spResult.Success)
                throw new AppException(spResult.Message, 400);

            return ApiResponse<object>.Ok(
                new { id = spResult.Id, publicId = spResult.PublicId },
                spResult.Message);
        }

        public async Task<ApiResponse<PaginationResponseDto<CategorySectionResponseDto>>> GetAsync(CategorySectionQueryDto query, CancellationToken cancellationToken)
        {
            if (query.Id.HasValue && query.Id.Value != Guid.Empty)
            {
                var item = await _repository.GetByIdAsync(query.Id.Value, cancellationToken)
                    ?? throw new AppException("Category section not found.", 404);

                return ApiResponse<PaginationResponseDto<CategorySectionResponseDto>>.Ok(
                    PaginationResponseDto<CategorySectionResponseDto>.Create(new List<CategorySectionResponseDto> { item }, 1, 1, 1),
                    "Category section fetched successfully.");
            }

            var rows = await _repository.GetAllAsync(query, cancellationToken);
            int total = rows.FirstOrDefault()?.TotalRecords ?? 0;

            return ApiResponse<PaginationResponseDto<CategorySectionResponseDto>>.Ok(
                PaginationResponseDto<CategorySectionResponseDto>.Create(rows, total, query.PageNumber, query.PageSize),
                "Category sections fetched successfully.");
        }

        public async Task<ApiResponse<object>> DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            if (id == Guid.Empty)
                throw new AppException("Category section id is required for delete operation.", 400);

            var entity = new CategorySectionEntity { Id = id };
            var spResult = await _repository.DeleteAsync(entity, cancellationToken);
            if (!spResult.Success)
                throw new AppException(spResult.Message, 404);

            return ApiResponse<object>.Ok(new { id }, spResult.Message);
        }
    }
}
