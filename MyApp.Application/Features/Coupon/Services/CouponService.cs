using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.Coupon.Dtos;
using MyApp.Application.Features.Coupon.Interfaces;
using MyApp.Application.Features.Notification.Interfaces;
using MyApp.Domain.Entities;

namespace MyApp.Application.Features.Coupon.Services
{
    public class CouponService : ICouponService
    {
        private readonly ICouponRepository _repository;
        private readonly INotificationRepository _notificationRepository;
        private readonly IPushNotificationService _pushService;

        public CouponService(
            ICouponRepository repository,
            INotificationRepository notificationRepository,
            IPushNotificationService pushService)
        {
            _repository = repository;
            _notificationRepository = notificationRepository;
            _pushService = pushService;
        }

        public async Task<ApiResponse<object>> SaveAsync(SaveCouponDto dto, int? callerShopkeeperId, string callerRole, CancellationToken cancellationToken)
        {
            if (dto == null)
                throw new AppException("Coupon data is required.", 400);
            if (string.IsNullOrWhiteSpace(dto.Code))
                throw new AppException("Coupon code is required.", 400);
            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new AppException("Coupon title is required.", 400);
            if (dto.DiscountValue <= 0)
                throw new AppException("Discount value must be greater than zero.", 400);
            if (dto.DiscountType != "Percent" && dto.DiscountType != "Flat")
                throw new AppException("DiscountType must be 'Percent' or 'Flat'.", 400);
            if (dto.DiscountType == "Percent" && dto.DiscountValue > 90)
                throw new AppException("Percentage discount cannot exceed 90%.", 400);

            int? effectiveShopkeeperId = callerRole == "Shopkeeper"
                ? callerShopkeeperId
                : dto.ShopkeeperId;

            bool isNewOffer = !dto.Id.HasValue || dto.Id.Value == Guid.Empty;

            var entity = new CouponEntity
            {
                Id = dto.Id,
                ShopkeeperId = effectiveShopkeeperId,
                Code = dto.Code.Trim().ToUpperInvariant(),
                Title = dto.Title.Trim(),
                Description = dto.Description?.Trim(),
                DiscountType = dto.DiscountType,
                DiscountValue = dto.DiscountValue,
                MinOrderAmount = dto.MinOrderAmount,
                MaxDiscountAmount = dto.MaxDiscountAmount,
                UsageLimit = dto.UsageLimit,
                ValidFrom = dto.ValidFrom,
                ValidTo = dto.ValidTo,
                IsActive = dto.IsActive
            };

            var res = await _repository.SaveAsync(entity, cancellationToken);
            if (!res.Success)
                throw new AppException(res.Message, 400);

            if (isNewOffer && dto.IsActive)
            {
                await BroadcastOfferNotificationAsync(entity.Code, entity.Title, entity.MinOrderAmount, cancellationToken);
            }

            return ApiResponse<object>.Ok(new { id = res.Id, publicId = res.PublicId }, res.Message);
        }

        public async Task<ApiResponse<PaginationResponseDto<CouponResponseDto>>> GetAsync(CouponQueryDto query, CancellationToken cancellationToken)
        {
            if (query.Id.HasValue && query.Id.Value != Guid.Empty)
            {
                var item = await _repository.GetByIdAsync(query.Id.Value, cancellationToken)
                    ?? throw new AppException("Coupon not found.", 404);

                return ApiResponse<PaginationResponseDto<CouponResponseDto>>.Ok(
                    PaginationResponseDto<CouponResponseDto>.Create(new List<CouponResponseDto> { item }, 1, 1, 1),
                    "Coupon fetched successfully.");
            }

            var rows = await _repository.GetAllAsync(query, cancellationToken);
            int total = rows.FirstOrDefault()?.TotalRecords ?? 0;

            return ApiResponse<PaginationResponseDto<CouponResponseDto>>.Ok(
                PaginationResponseDto<CouponResponseDto>.Create(rows, total, query.PageNumber, query.PageSize),
                "Coupons fetched successfully.");
        }

        public async Task<ApiResponse<object>> ValidateAsync(string code, decimal subtotal, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new AppException("Coupon code is required.", 400);

            var coupon = await _repository.ValidateCodeAsync(code.Trim().ToUpperInvariant(), cancellationToken)
                ?? throw new AppException("Invalid or expired coupon code.", 404);

            if (subtotal < coupon.MinOrderAmount)
                throw new AppException($"Add ₹{(coupon.MinOrderAmount - subtotal):0.##} more to unlock {coupon.Code}.", 400);

            decimal discount = coupon.DiscountType == "Flat"
                ? coupon.DiscountValue
                : Math.Round((subtotal * coupon.DiscountValue) / 100m, 2);

            if (coupon.MaxDiscountAmount.HasValue && discount > coupon.MaxDiscountAmount.Value)
                discount = coupon.MaxDiscountAmount.Value;

            if (discount > subtotal)
                discount = subtotal;

            return ApiResponse<object>.Ok(new
            {
                coupon.Code,
                coupon.Title,
                coupon.DiscountType,
                coupon.DiscountValue,
                DiscountAmount = discount
            }, $"{coupon.Code} applied!");
        }

        public async Task<ApiResponse<object>> DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            if (id == Guid.Empty)
                throw new AppException("Coupon id is required for delete operation.", 400);

            var res = await _repository.DeleteAsync(new CouponEntity { Id = id }, cancellationToken);
            if (!res.Success)
                throw new AppException(res.Message, 404);

            return ApiResponse<object>.Ok(new { id }, res.Message);
        }

        private async Task BroadcastOfferNotificationAsync(string code, string title, decimal minOrderAmount, CancellationToken cancellationToken)
        {
            try
            {
                string notifTitle = $"New VillageMart Offer: {code}";
                string notifBody = $"{title} — use code {code} on orders above ₹{minOrderAmount:0.##}!";

                var userIds = await _notificationRepository.BroadcastOfferAsync(
                    notifTitle, notifBody, "web", "offer", "/shop", code, cancellationToken);

                var push = new PushNotification(
                    Title: notifTitle,
                    Body: notifBody,
                    Data: new Dictionary<string, string>
                    {
                        ["type"] = "new_offer",
                        ["couponCode"] = code,
                        ["link"] = "/shop"
                    });

                foreach (int uid in userIds.Distinct())
                {
                    await _pushService.SendToUserAsync(uid, push, cancellationToken);
                }
            }
            catch
            {
                // Keep coupon creation resilient if push broadcast encounters transient failures
            }
        }
    }
}
