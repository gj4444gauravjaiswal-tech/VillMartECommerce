using MyApp.Domain.Entities;

namespace MyApp.Application.Features.Country.Interfaces
{
    public interface ICountryRepository
    {
        Task<CountryEntity> CreateAsync(CountryEntity country);

        Task<List<CountryEntity>> GetAllAsync();

        Task<CountryEntity?> GetByIdAsync(int id);

        Task<CountryEntity?> UpdateAsync(CountryEntity country);

        Task<bool> DeleteAsync(int id);
    }
}