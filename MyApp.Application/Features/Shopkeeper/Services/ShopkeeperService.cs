using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.Shopkeeper.Dtos;
using MyApp.Application.Features.Shopkeeper.Interfaces;
using MyApp.Domain.Entities;

namespace MyApp.Application.Features.Shopkeeper.Services
{
    public class ShopkeeperService : IShopkeeperService
    {
        private readonly IShopkeeperRepository _repository;
        private readonly IPushNotificationService _pushService;

        public ShopkeeperService(IShopkeeperRepository repository, IPushNotificationService pushService)
        {
            _repository = repository;
            _pushService = pushService;
        }

        public async Task<ApiResponse<object>> SaveAsync(
            SaveShopkeeperDto dto,
            int userId,
            string? logoUrl,
            string? bannerUrl,
            CancellationToken cancellationToken)
        {
            if (dto == null)
                throw new AppException("Shopkeeper company data is required.", 400);
            if (string.IsNullOrWhiteSpace(dto.CompanyName))
                throw new AppException("Company name is required.", 400);
            if (string.IsNullOrWhiteSpace(dto.ShopName))
                throw new AppException("Shop / Store name is required.", 400);
            if (string.IsNullOrWhiteSpace(dto.OwnerName))
                throw new AppException("Owner name is required.", 400);
            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new AppException("Business email is required.", 400);
            if (string.IsNullOrWhiteSpace(dto.Phone))
                throw new AppException("Business phone number is required.", 400);
            if (string.IsNullOrWhiteSpace(dto.Address) || string.IsNullOrWhiteSpace(dto.Pincode))
                throw new AppException("Complete shop address and pincode are required.", 400);

            var entity = new ShopkeeperEntity
            {
                Id = dto.Id,
                UserId = userId,
                CompanyName = dto.CompanyName.Trim(),
                ShopName = dto.ShopName.Trim(),
                OwnerName = dto.OwnerName.Trim(),
                Email = dto.Email.Trim(),
                Phone = dto.Phone.Trim(),
                GstNumber = dto.GstNumber?.Trim(),
                PanNumber = dto.PanNumber?.Trim(),
                FssaiLicense = dto.FssaiLicense?.Trim(),
                BankAccountName = dto.BankAccountName?.Trim(),
                BankAccountNumber = dto.BankAccountNumber?.Trim(),
                IfscCode = dto.IfscCode?.Trim(),
                LogoUrl = logoUrl,
                BannerUrl = bannerUrl,
                Address = dto.Address.Trim(),
                CityId = dto.CityId,
                StateId = dto.StateId,
                CountryId = dto.CountryId,
                Pincode = dto.Pincode.Trim(),
                DeliveryEtaMinutes = dto.DeliveryEtaMinutes <= 0 ? 10 : dto.DeliveryEtaMinutes
            };

            var res = await _repository.SaveAsync(entity, cancellationToken);
            if (!res.Success)
                throw new AppException(res.Message, 400);

            return ApiResponse<object>.Ok(
                new { id = res.Id, publicId = res.PublicId },
                res.Message);
        }

        public async Task<ApiResponse<object>> UpdateApprovalAsync(ShopkeeperApprovalDto dto, int adminUserId, CancellationToken cancellationToken)
        {
            if (dto.Id == Guid.Empty)
                throw new AppException("Shopkeeper Id is required.", 400);

            var allowed = new[] { "Pending", "Approved", "Rejected", "Suspended" };
            if (!allowed.Contains(dto.ApprovalStatus))
                throw new AppException("ApprovalStatus must be Pending, Approved, Rejected, or Suspended.", 400);

            var shop = await _repository.GetByIdOrUserAsync(dto.Id, null, cancellationToken)
                ?? throw new AppException("Shopkeeper not found.", 404);

            var entity = new ShopkeeperEntity
            {
                Id = dto.Id,
                ApprovalStatus = dto.ApprovalStatus,
                ApprovedBy = adminUserId,
                RejectionReason = dto.RejectionReason?.Trim(),
                CommissionPercent = dto.CommissionPercent
            };

            var res = await _repository.UpdateApprovalAsync(entity, cancellationToken);
            if (!res.Success)
                throw new AppException(res.Message, 400);

            try
            {
                await _pushService.SendToUserAsync(
                    shop.UserId,
                    new PushNotification(
                        Title: $"VillageMart Seller Status: {dto.ApprovalStatus}",
                        Body: dto.ApprovalStatus == "Approved"
                            ? $"Congratulations! {shop.ShopName} is now live on VillageMart."
                            : $"Your store {shop.ShopName} status changed to {dto.ApprovalStatus}.",
                        Data: new Dictionary<string, string>
                        {
                            ["type"] = "shopkeeper_approval",
                            ["status"] = dto.ApprovalStatus
                        }),
                    cancellationToken);
            }
            catch
            {
                // Push failures must not roll back approval updates
            }

            return ApiResponse<object>.Ok(new { id = dto.Id, approvalStatus = dto.ApprovalStatus }, res.Message);
        }

        public async Task<ApiResponse<PaginationResponseDto<ShopkeeperResponseDto>>> GetAsync(ShopkeeperQueryDto query, CancellationToken cancellationToken)
        {
            if (query.Id.HasValue && query.Id.Value != Guid.Empty)
            {
                var item = await _repository.GetByIdOrUserAsync(query.Id.Value, null, cancellationToken)
                    ?? throw new AppException("Shopkeeper not found.", 404);

                return ApiResponse<PaginationResponseDto<ShopkeeperResponseDto>>.Ok(
                    PaginationResponseDto<ShopkeeperResponseDto>.Create(new List<ShopkeeperResponseDto> { item }, 1, 1, 1),
                    "Shopkeeper fetched successfully.");
            }

            var rows = await _repository.GetAllAsync(query, cancellationToken);
            int total = rows.FirstOrDefault()?.TotalRecords ?? 0;

            return ApiResponse<PaginationResponseDto<ShopkeeperResponseDto>>.Ok(
                PaginationResponseDto<ShopkeeperResponseDto>.Create(rows, total, query.PageNumber, query.PageSize),
                "Shopkeepers fetched successfully.");
        }

        public async Task<ApiResponse<ShopkeeperResponseDto>> GetMyShopAsync(int userId, CancellationToken cancellationToken)
        {
            var shop = await _repository.GetByIdOrUserAsync(null, userId, cancellationToken)
                ?? throw new AppException("No shopkeeper profile registered for this account yet.", 404);

            return ApiResponse<ShopkeeperResponseDto>.Ok(shop, "Shopkeeper profile fetched.");
        }

        public async Task<ApiResponse<ShopkeeperDashboardDto>> GetDashboardAsync(int shopkeeperId, CancellationToken cancellationToken)
        {
            if (shopkeeperId <= 0)
                throw new AppException("Valid Shopkeeper ID is required.", 400);

            var stats = await _repository.GetDashboardAsync(shopkeeperId, cancellationToken);
            return ApiResponse<ShopkeeperDashboardDto>.Ok(stats, "Shopkeeper dashboard fetched.");
        }

        public async Task<ApiResponse<PaginationResponseDto<ShopkeeperCustomerDto>>> GetCustomersAsync(int shopkeeperId, PaginationRequestDto query, CancellationToken cancellationToken)
        {
            if (shopkeeperId <= 0)
                throw new AppException("Valid Shopkeeper ID is required.", 400);

            var rows = await _repository.GetCustomersAsync(shopkeeperId, query, cancellationToken);
            int total = rows.FirstOrDefault()?.TotalRecords ?? 0;

            return ApiResponse<PaginationResponseDto<ShopkeeperCustomerDto>>.Ok(
                PaginationResponseDto<ShopkeeperCustomerDto>.Create(rows, total, query.PageNumber, query.PageSize),
                "Shopkeeper customers fetched.");
        }

        public async Task<ApiResponse<object>> DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            if (id == Guid.Empty)
                throw new AppException("Shopkeeper id is required for delete operation.", 400);

            var res = await _repository.DeleteAsync(new ShopkeeperEntity { Id = id }, cancellationToken);
            if (!res.Success)
                throw new AppException(res.Message, 404);

            return ApiResponse<object>.Ok(new { id }, res.Message);
        }
    }
}
