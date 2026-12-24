using MyApp.Application.Common.Models;
using MyApp.Application.Features.UserAddress.Dtos;
using MyApp.Domain.Entities;

namespace MyApp.Application.Features.UserAddress.Interfaces
{
    public interface IUserAddressRepository
    {
        Task<SpActionResultDto> SaveAsync(UserAddressEntity entity, CancellationToken cancellationToken);
        Task<SpActionResultDto> DeleteAsync(UserAddressEntity entity, CancellationToken cancellationToken);
        Task<UserAddressResponseDto?> GetByIdAsync(Guid id, int userId, CancellationToken cancellationToken);
        Task<List<UserAddressResponseDto>> GetAllAsync(int userId, CancellationToken cancellationToken);
    }

    public interface IUserAddressService
    {
        Task<ApiResponse<object>> SaveAsync(SaveUserAddressDto dto, int userId, CancellationToken cancellationToken);
        Task<ApiResponse<PaginationResponseDto<UserAddressResponseDto>>> GetAsync(Guid? id, int userId, CancellationToken cancellationToken);
        Task<ApiResponse<object>> DeleteAsync(Guid id, int userId, CancellationToken cancellationToken);
    }
}
