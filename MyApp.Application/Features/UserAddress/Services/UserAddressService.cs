using MyApp.Application.Common.Models;
using MyApp.Application.Features.UserAddress.Dtos;
using MyApp.Application.Features.UserAddress.Interfaces;
using MyApp.Domain.Entities;

namespace MyApp.Application.Features.UserAddress.Services
{
    public class UserAddressService : IUserAddressService
    {
        private readonly IUserAddressRepository _repository;

        public UserAddressService(IUserAddressRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiResponse<object>> SaveAsync(SaveUserAddressDto dto, int userId, CancellationToken cancellationToken)
        {
            if (dto == null)
                throw new AppException("Address payload is required.", 400);
            if (string.IsNullOrWhiteSpace(dto.RecipientName))
                throw new AppException("Recipient name is required.", 400);
            if (string.IsNullOrWhiteSpace(dto.Phone))
                throw new AppException("Phone number is required.", 400);
            if (string.IsNullOrWhiteSpace(dto.Street))
                throw new AppException("Street address is required.", 400);
            if (string.IsNullOrWhiteSpace(dto.City) || string.IsNullOrWhiteSpace(dto.Pincode))
                throw new AppException("City and Pincode are required.", 400);

            var entity = new UserAddressEntity
            {
                Id = dto.Id,
                UserId = userId,
                Label = string.IsNullOrWhiteSpace(dto.Label) ? "Home" : dto.Label.Trim(),
                RecipientName = dto.RecipientName.Trim(),
                Phone = dto.Phone.Trim(),
                Street = dto.Street.Trim(),
                Landmark = dto.Landmark?.Trim(),
                City = dto.City.Trim(),
                State = dto.State?.Trim(),
                Pincode = dto.Pincode.Trim(),
                IsDefault = dto.IsDefault
            };

            var res = await _repository.SaveAsync(entity, cancellationToken);
            if (!res.Success)
                throw new AppException(res.Message, 400);

            return ApiResponse<object>.Ok(new { id = res.Id, publicId = res.PublicId }, res.Message);
        }

        public async Task<ApiResponse<PaginationResponseDto<UserAddressResponseDto>>> GetAsync(Guid? id, int userId, CancellationToken cancellationToken)
        {
            if (id.HasValue && id.Value != Guid.Empty)
            {
                var item = await _repository.GetByIdAsync(id.Value, userId, cancellationToken)
                    ?? throw new AppException("Address not found.", 404);

                return ApiResponse<PaginationResponseDto<UserAddressResponseDto>>.Ok(
                    PaginationResponseDto<UserAddressResponseDto>.Create(new List<UserAddressResponseDto> { item }, 1, 1, 1),
                    "Address fetched successfully.");
            }

            var rows = await _repository.GetAllAsync(userId, cancellationToken);
            return ApiResponse<PaginationResponseDto<UserAddressResponseDto>>.Ok(
                PaginationResponseDto<UserAddressResponseDto>.Create(rows, rows.Count, 1, Math.Max(1, rows.Count)),
                "Addresses fetched successfully.");
        }

        public async Task<ApiResponse<object>> DeleteAsync(Guid id, int userId, CancellationToken cancellationToken)
        {
            if (id == Guid.Empty)
                throw new AppException("Address id is required.", 400);

            var res = await _repository.DeleteAsync(new UserAddressEntity { Id = id, UserId = userId }, cancellationToken);
            if (!res.Success)
                throw new AppException(res.Message, 404);

            return ApiResponse<object>.Ok(new { id }, res.Message);
        }
    }
}
