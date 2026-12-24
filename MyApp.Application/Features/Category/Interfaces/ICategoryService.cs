using MyApp.Application.Common.Models;
using MyApp.Application.Features.Category.Dtos;
using MyApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Application.Features.Category.Interfaces
{
    public interface ICategoryService
    {
        Task<ApiResponse<object>> SaveCategory(SaveCategoryDto dto,string? path, CancellationToken cancellationToken);
        Task<List<CategoryResponseDto>> GetCategory(Guid? Id ,CancellationToken cancellationToken);
        Task<ApiResponse<object>> DeleteCategory(Guid Id, CancellationToken cancellationToken);
    }
}
