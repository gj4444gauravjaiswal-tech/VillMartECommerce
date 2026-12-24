using MyApp.Application.Common.Models;
using MyApp.Application.Features.AdminManagement.Dtos;

namespace MyApp.Application.Features.AdminManagement.Interfaces
{
    public interface IAdminRepository
    {
        Task<AdminDashboardDto> GetDashboardAsync(CancellationToken cancellationToken);
        Task<List<AdminUserDto>> GetUsersAsync(AdminUserQueryDto query, CancellationToken cancellationToken);
        Task<SpActionResultDto> ToggleUserStatusAsync(int userId, bool? status, CancellationToken cancellationToken);
        Task<SpActionResultDto> UpdateUserRoleAsync(int userId, string roleName, CancellationToken cancellationToken);
        Task<List<DeliveryPartnerDto>> GetDeliveryPartnersAsync(CancellationToken cancellationToken);
        Task<List<AdminCommissionLedgerDto>> GetCommissionLedgerAsync(PaginationRequestDto query, CancellationToken cancellationToken);
    }

    public interface IAdminService
    {
        Task<ApiResponse<AdminDashboardDto>> GetDashboardAsync(CancellationToken cancellationToken);
        Task<ApiResponse<PaginationResponseDto<AdminUserDto>>> GetUsersAsync(AdminUserQueryDto query, CancellationToken cancellationToken);
        Task<ApiResponse<object>> UpdateUserAsync(UpdateAdminUserDto dto, CancellationToken cancellationToken);
        Task<ApiResponse<List<DeliveryPartnerDto>>> GetDeliveryPartnersAsync(CancellationToken cancellationToken);
        Task<ApiResponse<PaginationResponseDto<AdminCommissionLedgerDto>>> GetCommissionLedgerAsync(PaginationRequestDto query, CancellationToken cancellationToken);
    }
}
