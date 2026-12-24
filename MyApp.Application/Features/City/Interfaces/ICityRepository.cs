using MyApp.Application.Features.City.Dtos;
using MyApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Application.Features.City.Interfaces
{
    public interface ICityRepository
    {
        Task<bool> CreateAsync(CityEntity city);
        Task<List<CityResponseDto>> GetAllAsync();
        Task<CityResponseDto?> GetByIdAsync(int id);
        Task<bool> UpdateAsync(CityEntity city);
        Task<bool> DeleteAsync(DeleteCityRequest request);
    }
}
