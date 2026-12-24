using MyApp.Application.Common.Models;
using MyApp.Application.Features.AdminManagement.Dtos;
using MyApp.Application.Features.AdminManagement.Interfaces;

namespace MyApp.Application.Features.AdminManagement.Services
{
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository _repository;

        public AdminService(IAdminRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiResponse<AdminDashboardDto>> GetDashboardAsync(CancellationToken cancellationToken)
        {
            var stats = await _repository.GetDashboardAsync(cancellationToken);
            return ApiResponse<AdminDashboardDto>.Ok(stats, "Admin dashboard stats fetched.");
        }

        public async Task<ApiResponse<PaginationResponseDto<AdminUserDto>>> GetUsersAsync(AdminUserQueryDto query, CancellationToken cancellationToken)
        {
            var rows = await _repository.GetUsersAsync(query, cancellationToken);
            int total = rows.FirstOrDefault()?.TotalRecords ?? 0;

            return ApiResponse<PaginationResponseDto<AdminUserDto>>.Ok(
                PaginationResponseDto<AdminUserDto>.Create(rows, total, query.PageNumber, query.PageSize),
                "Users fetched successfully.");
        }

        public async Task<ApiResponse<object>> UpdateUserAsync(UpdateAdminUserDto dto, CancellationToken cancellationToken)
        {
            if (dto.UserId <= 0)
                throw new AppException("Valid UserId is required.", 400);

            if (!string.IsNullOrWhiteSpace(dto.RoleName))
            {
                var roleRes = await _repository.UpdateUserRoleAsync(dto.UserId, dto.RoleName.Trim(), cancellationToken);
                if (!roleRes.Success)
                    throw new AppException(roleRes.Message, 400);
            }

            if (dto.Status.HasValue)
            {
                var statusRes = await _repository.ToggleUserStatusAsync(dto.UserId, dto.Status, cancellationToken);
                if (!statusRes.Success)
                    throw new AppException(statusRes.Message, 400);
            }

            return ApiResponse<object>.Ok(new { userId = dto.UserId }, "User updated successfully.");
        }

        public async Task<ApiResponse<List<DeliveryPartnerDto>>> GetDeliveryPartnersAsync(CancellationToken cancellationToken)
        {
            var list = await _repository.GetDeliveryPartnersAsync(cancellationToken);
            return ApiResponse<List<DeliveryPartnerDto>>.Ok(list, "Delivery partners fetched successfully.");
        }

        public async Task<ApiResponse<PaginationResponseDto<AdminCommissionLedgerDto>>> GetCommissionLedgerAsync(PaginationRequestDto query, CancellationToken cancellationToken)
        {
            var rows = await _repository.GetCommissionLedgerAsync(query, cancellationToken);
            int total = rows.FirstOrDefault()?.TotalRecords ?? 0;

            return ApiResponse<PaginationResponseDto<AdminCommissionLedgerDto>>.Ok(
                PaginationResponseDto<AdminCommissionLedgerDto>.Create(rows, total, query.PageNumber, query.PageSize),
                "Admin commission ledger fetched successfully.");
        }
    }
}
