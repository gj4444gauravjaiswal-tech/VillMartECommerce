using MyApp.Application.Features.City.Dtos;
using MyApp.Application.Features.City.Interfaces;
using MyApp.Domain.Entities;

namespace MyApp.Application.Features.City.Services
{
    public class CityService : ICityService
    {
        private readonly ICityRepository _cityRepository;
        public CityService(ICityRepository cityRepository)
        {
            _cityRepository = cityRepository;
        }
        public Task<bool> CreateAsync(CreateCityDto dto)
        {
            try
            {
                var city = new CityEntity
                {
                    Cit_Name = dto.CityName,
                    St_Id = dto.StateId
                };
                return _cityRepository.CreateAsync(city);

            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<bool> DeleteAsync(DeleteCityRequest request)
        {
            if (request.Ids == null || request.Ids.Count == 0)
                throw new ArgumentException("Invalid city ID.");

            request.Ids = request.Ids.Distinct().ToList();
            return await _cityRepository.DeleteAsync(request);
        }

        public Task<List<CityResponseDto>> GetAllAsync()
        {
            try
            {
                var result = _cityRepository.GetAllAsync();
                if (result == null)
                {
                    throw new Exception("No cities found.");
                }
                return result;

            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public Task<CityResponseDto?> GetByIdAsync(int id)
        {
            try
            {
                var result = _cityRepository.GetByIdAsync(id);
                if (result == null)
                {
                    throw new Exception("City not found.");
                }
                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public Task<bool> UpdateAsync(int id, UpdateCityDto dto)
        {
            try
            {
                if (id == 0)
                {
                    throw new ArgumentException("City Not Found.");
                }
                var city = new CityEntity
                {
                    Id = id,
                    Cit_Name = dto.CityName,
                    St_Id = dto.StateId
                };
                var result = _cityRepository.UpdateAsync(city);
                if (result == null)
                {
                    throw new Exception("City not found.");
                }
                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}