using MyApp.Application.Common.Models;
using MyApp.Application.Features.Category.Dtos;
using MyApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Application.Features.Category.Interfaces
{
    public interface ICategoryRepository
    {
        Task<ApiResponse<object>> CreateCategory(CategoryEntity entity, CancellationToken cancellationToken);
        Task<List<CategoryResponseDto>> GetCategoryById(Guid? Id, CancellationToken cancellationToken);
        Task<List<CategoryResponseDto>> GetCategory(CancellationToken cancellationToken);
        Task<ApiResponse<object>> DeleteCategory(Guid Id, CancellationToken cancellationToken);
    }
}
