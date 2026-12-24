using MyApp.Application.Common.Models;
using MyApp.Application.Features.CategorySection.Dtos;
using MyApp.Domain.Entities;

namespace MyApp.Application.Features.CategorySection.Interfaces
{
    public interface ICategorySectionRepository
    {
        Task<SpActionResultDto> SaveAsync(CategorySectionEntity entity, CancellationToken cancellationToken);
        Task<SpActionResultDto> DeleteAsync(CategorySectionEntity entity, CancellationToken cancellationToken);
        Task<CategorySectionResponseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<List<CategorySectionResponseDto>> GetAllAsync(CategorySectionQueryDto query, CancellationToken cancellationToken);
    }

    public interface ICategorySectionService
    {
        Task<ApiResponse<object>> SaveAsync(SaveCategorySectionDto dto, string? imagePath, CancellationToken cancellationToken);
        Task<ApiResponse<PaginationResponseDto<CategorySectionResponseDto>>> GetAsync(CategorySectionQueryDto query, CancellationToken cancellationToken);
        Task<ApiResponse<object>> DeleteAsync(Guid id, CancellationToken cancellationToken);
    }
}
