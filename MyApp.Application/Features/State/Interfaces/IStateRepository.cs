using MyApp.Domain.Entities;

namespace MyApp.Application.Features.State.Interfaces
{
    public interface IStateRepository
    {
        Task<StateEntity> CreateAsync(StateEntity state);

        Task<List<StateEntity>> GetAllAsync();

        Task<StateEntity?> GetByIdAsync(int id);

        Task<StateEntity?> UpdateAsync(StateEntity state);

        Task<bool> DeleteAsync(int id);
    }
}