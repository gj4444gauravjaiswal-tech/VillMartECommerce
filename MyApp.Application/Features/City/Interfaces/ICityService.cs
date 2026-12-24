using MyApp.Application.Features.City.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Application.Features.City.Interfaces
{
    public interface ICityService
    {
        Task<bool> CreateAsync(CreateCityDto dto);
        Task<List<CityResponseDto>> GetAllAsync();
        Task<CityResponseDto?> GetByIdAsync(int id);
        Task<bool> UpdateAsync(int id, UpdateCityDto dto);
        Task<bool> DeleteAsync(DeleteCityRequest request);
    }
}
