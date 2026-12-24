using MyApp.Application.Common.Models;
using MyApp.Application.Features.Category.Dtos;
using MyApp.Application.Features.Category.Interfaces;
using MyApp.Domain.Entities;

namespace MyApp.Application.Features.Category.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _catRepo;

        public CategoryService(ICategoryRepository catRepo)
        {
            _catRepo = catRepo;
        }

        public async Task<ApiResponse<object>> SaveCategory(SaveCategoryDto dto, string? path, CancellationToken cancellationToken)
        {
            if (dto == null)
                throw new AppException("Category data is required.", 400);

            if (string.IsNullOrWhiteSpace(dto.CategoryName))
                throw new AppException("CategoryName is required.", 400);

            if (dto.CategoryName.Trim().Length > 200)
                throw new AppException("CategoryName cannot exceed 200 characters.", 400);

            var entity = new CategoryEntity
            {
                Id = dto.Id,
                CategoryName = dto.CategoryName.Trim(),
                CategoryImage = path ?? string.Empty
            };

            return await _catRepo.CreateCategory(entity, cancellationToken);
        }

        public async Task<List<CategoryResponseDto>> GetCategory(Guid? Id, CancellationToken cancellationToken)
        {
            if (Id.HasValue)
            {
                if (Id.Value == Guid.Empty)
                    throw new AppException("Valid Category Id is required.", 400);

                return await _catRepo.GetCategoryById(Id, cancellationToken);
            }

            return await _catRepo.GetCategory(cancellationToken);
        }

        public async Task<ApiResponse<object>> DeleteCategory(Guid Id, CancellationToken cancellationToken)
        {
            if (Id == Guid.Empty)
                throw new AppException("Category Id is required for delete operation.", 400);

            return await _catRepo.DeleteCategory(Id, cancellationToken);
        }
    }
}
