using System.Text.Json;
using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.Notification.Interfaces;
using MyApp.Application.Features.Order.Dtos;
using MyApp.Application.Features.Order.Interfaces;
using MyApp.Application.Features.Shopkeeper.Interfaces;
using MyApp.Domain.Entities;

namespace MyApp.Application.Features.Order.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;
        private readonly INotificationRepository _notificationRepository;
        private readonly IPushNotificationService _pushService;
        private readonly IShopkeeperRepository _shopkeeperRepository;

        private static readonly string[] AllowedStatuses =
            ["Placed", "Confirmed", "Packed", "OutForDelivery", "Delivered", "Cancelled"];

        public OrderService(
            IOrderRepository repository,
            INotificationRepository notificationRepository,
            IPushNotificationService pushService,
            IShopkeeperRepository shopkeeperRepository)
        {
            _repository = repository;
            _notificationRepository = notificationRepository;
            _pushService = pushService;
            _shopkeeperRepository = shopkeeperRepository;
        }

        public async Task<ApiResponse<object>> SaveAsync(SaveOrderDto dto, int callerUserId, string callerRole, CancellationToken cancellationToken)
        {
            if (dto == null)
                throw new AppException("Order request is required.", 400);

            // UPDATE ORDER STATUS FLOW (Shopkeeper, DeliveryPartner, or Admin)
            if ((dto.Id.HasValue && dto.Id.Value != Guid.Empty) || dto.OrderId.HasValue)
            {
                if (string.IsNullOrWhiteSpace(dto.OrderStatus) || !AllowedStatuses.Contains(dto.OrderStatus))
                    throw new AppException("Valid OrderStatus is required (Placed, Confirmed, Packed, OutForDelivery, Delivered, Cancelled).", 400);

                var existing = await _repository.GetByIdAsync(dto.Id, dto.OrderId, cancellationToken)
                    ?? throw new AppException("Order not found.", 404);

                var updateEntity = new OrderStatusUpdateEntity
                {
                    PublicId = dto.Id,
                    OrderId = dto.OrderId ?? existing.Id,
                    OrderStatus = dto.OrderStatus,
                    Remarks = dto.Remarks?.Trim(),
                    DeliveryPartnerId = dto.DeliveryPartnerId,
                    UpdatedByUserId = callerUserId,
                    UpdatedByRole = callerRole
                };

                var updateRes = await _repository.UpdateOrderStatusAsync(updateEntity, cancellationToken);
                if (!updateRes.Success)
                    throw new AppException(updateRes.Message, 400);

                await NotifyCustomerAsync(
                    existing.UserId,
                    $"Order {existing.OrderNumber} is {dto.OrderStatus}",
                    GetStatusNotificationBody(existing.OrderNumber, dto.OrderStatus, existing.DeliveryPartnerName),
                    existing.OrderNumber,
                    "/orders",
                    cancellationToken);

                return ApiResponse<object>.Ok(
                    new { id = updateRes.Id, publicId = updateRes.PublicId, orderNumber = updateRes.OrderNumber, orderStatus = dto.OrderStatus },
                    updateRes.Message);
            }

            // CREATE ORDER FLOW
            if (string.IsNullOrWhiteSpace(dto.ShippingName) || string.IsNullOrWhiteSpace(dto.ShippingPhone))
                throw new AppException("Recipient name and phone number are required.", 400);

            if (string.IsNullOrWhiteSpace(dto.ShippingAddress) || string.IsNullOrWhiteSpace(dto.ShippingCity) || string.IsNullOrWhiteSpace(dto.ShippingPincode))
                throw new AppException("Complete shipping address, city, and pincode are required.", 400);

            if (dto.Items == null || dto.Items.Count == 0)
                throw new AppException("At least one product is required to place an order.", 400);

            foreach (var item in dto.Items)
            {
                if (item.Quantity <= 0)
                    throw new AppException($"Invalid quantity for {item.ProductTitle}.", 400);
                if (item.UnitPrice < 0)
                    throw new AppException($"Invalid price for {item.ProductTitle}.", 400);
            }

            var entity = new OrderEntity
            {
                UserId = callerUserId,
                AddressId = dto.AddressId,
                HubId = dto.HubId,
                ShippingName = dto.ShippingName.Trim(),
                ShippingPhone = dto.ShippingPhone.Trim(),
                ShippingAddress = dto.ShippingAddress.Trim(),
                ShippingCity = dto.ShippingCity.Trim(),
                ShippingPincode = dto.ShippingPincode.Trim(),
                DeliverySlot = string.IsNullOrWhiteSpace(dto.DeliverySlot) ? "Express" : dto.DeliverySlot.Trim(),
                EtaMinutes = dto.EtaMinutes <= 0 ? 10 : dto.EtaMinutes,
                CouponCode = dto.CouponCode?.Trim().ToUpperInvariant(),
                PaymentMethod = string.IsNullOrWhiteSpace(dto.PaymentMethod) ? "Razorpay" : dto.PaymentMethod.Trim(),
                Notes = dto.Notes?.Trim(),
                ItemsJson = JsonSerializer.Serialize(dto.Items, new JsonSerializerOptions(JsonSerializerDefaults.Web))
            };

            var res = await _repository.CreateOrderAsync(entity, cancellationToken);
            if (!res.Success)
                throw new AppException(res.Message, 400);

            var createdOrder = await _repository.GetByIdAsync(res.PublicId, res.Id, cancellationToken);

            await NotifyCustomerAsync(
                callerUserId,
                $"Order {res.OrderNumber} Placed!",
                $"Thanks for shopping on VillageMart! Delivery fee: ₹{createdOrder?.DeliveryFee ?? 0:0.##} (Free above ₹149).",
                res.OrderNumber ?? string.Empty,
                "/orders",
                cancellationToken);

            // Notify each Shopkeeper whose product was ordered
            foreach (int shopId in dto.Items.Where(i => i.ShopkeeperId.HasValue).Select(i => i.ShopkeeperId!.Value).Distinct())
            {
                try
                {
                    var shop = await _shopkeeperRepository.GetByIdOrUserAsync(null, null, cancellationToken);
                    // Lookup shopkeeper by numeric ID via GetAllAsync when needed
                    var allShops = await _shopkeeperRepository.GetAllAsync(new Shopkeeper.Dtos.ShopkeeperQueryDto { PageNumber = 1, PageSize = 100 }, cancellationToken);
                    var targetShop = allShops.FirstOrDefault(s => s.NumericId == shopId);
                    if (targetShop != null)
                    {
                        await NotifyCustomerAsync(
                            targetShop.UserId,
                            $"New Order {res.OrderNumber} Received!",
                            $"You received a new VillageMart order from {dto.ShippingName}. Please confirm & pack quickly!",
                            res.OrderNumber ?? string.Empty,
                            "/shopkeeper/orders",
                            cancellationToken);
                    }
                }
                catch
                {
                    // Never block order creation on seller notification failure
                }
            }

            return ApiResponse<object>.Ok(
                new
                {
                    id = res.Id,
                    publicId = res.PublicId,
                    orderNumber = res.OrderNumber,
                    totalAmount = createdOrder?.TotalAmount ?? 0,
                    deliveryFee = createdOrder?.DeliveryFee ?? 0,
                    subtotal = createdOrder?.Subtotal ?? 0,
                    adminCommissionTotal = createdOrder?.AdminCommissionTotal ?? 0,
                    shopkeeperNetTotal = createdOrder?.ShopkeeperNetTotal ?? 0
                },
                res.Message);
        }

        public async Task<ApiResponse<PaginationResponseDto<OrderResponseDto>>> GetAsync(
            OrderQueryDto query,
            int callerUserId,
            string callerRole,
            int? callerShopkeeperId,
            CancellationToken cancellationToken)
        {
            if (query.Id.HasValue && query.Id.Value != Guid.Empty)
            {
                var order = await _repository.GetByIdAsync(query.Id.Value, null, cancellationToken)
                    ?? throw new AppException("Order not found.", 404);

                if (callerRole == "User" && order.UserId != callerUserId)
                    throw new AppException("You do not have permission to view this order.", 403);

                order.Items = await _repository.GetOrderItemsAsync(order.Id, cancellationToken);
                order.StatusHistory = await _repository.GetOrderStatusHistoryAsync(order.Id, cancellationToken);

                return ApiResponse<PaginationResponseDto<OrderResponseDto>>.Ok(
                    PaginationResponseDto<OrderResponseDto>.Create(new List<OrderResponseDto> { order }, 1, 1, 1),
                    "Order fetched successfully.");
            }

            if (callerRole == "User")
                query.UserId = callerUserId;
            else if (callerRole == "Shopkeeper")
                query.ShopkeeperId = callerShopkeeperId;

            var rows = await _repository.GetAllAsync(query, cancellationToken);
            foreach (var row in rows)
            {
                row.Items = await _repository.GetOrderItemsAsync(row.Id, cancellationToken);
                row.StatusHistory = await _repository.GetOrderStatusHistoryAsync(row.Id, cancellationToken);
            }

            int total = rows.FirstOrDefault()?.TotalRecords ?? 0;

            return ApiResponse<PaginationResponseDto<OrderResponseDto>>.Ok(
                PaginationResponseDto<OrderResponseDto>.Create(rows, total, query.PageNumber, query.PageSize),
                "Orders fetched successfully.");
        }

        public async Task<ApiResponse<object>> CancelAsync(Guid publicId, int callerUserId, string callerRole, CancellationToken cancellationToken)
        {
            if (publicId == Guid.Empty)
                throw new AppException("Order id is required.", 400);

            var order = await _repository.GetByIdAsync(publicId, null, cancellationToken)
                ?? throw new AppException("Order not found.", 404);

            if (callerRole == "User" && order.UserId != callerUserId)
                throw new AppException("You cannot cancel another user's order.", 403);

            if (order.OrderStatus == "Delivered")
                throw new AppException("Delivered orders cannot be cancelled.", 400);

            var res = await _repository.UpdateOrderStatusAsync(new OrderStatusUpdateEntity
            {
                PublicId = publicId,
                OrderId = order.Id,
                OrderStatus = "Cancelled",
                Remarks = $"Cancelled by {callerRole}.",
                UpdatedByUserId = callerUserId,
                UpdatedByRole = callerRole
            }, cancellationToken);

            if (!res.Success)
                throw new AppException(res.Message, 400);

            await NotifyCustomerAsync(
                order.UserId,
                $"Order {order.OrderNumber} Cancelled",
                $"Your VillageMart order {order.OrderNumber} has been cancelled.",
                order.OrderNumber,
                "/orders",
                cancellationToken);

            return ApiResponse<object>.Ok(new { id = publicId }, res.Message);
        }

        private async Task NotifyCustomerAsync(
            int userId,
            string title,
            string body,
            string referenceId,
            string actionUrl,
            CancellationToken cancellationToken)
        {
            try
            {
                await _notificationRepository.InsertAsync(userId, title, body, "web", "order", actionUrl, referenceId, cancellationToken);
                await _pushService.SendToUserAsync(
                    userId,
                    new PushNotification(
                        Title: title,
                        Body: body,
                        Data: new Dictionary<string, string>
                        {
                            ["type"] = "order_status",
                            ["referenceId"] = referenceId,
                            ["link"] = actionUrl
                        }),
                    cancellationToken);
            }
            catch
            {
                // Keep order transaction resilient if push delivery fails
            }
        }

        private static string GetStatusNotificationBody(string orderNumber, string status, string? riderName) => status switch
        {
            "Confirmed" => $"Order {orderNumber} has been confirmed by the store.",
            "Packed" => $"Order {orderNumber} is packed and ready for pickup!",
            "OutForDelivery" => $"{riderName ?? "Our VillageMart rider"} is on the way with order {orderNumber}!",
            "Delivered" => $"Order {orderNumber} delivered! Thank you for shopping with VillageMart.",
            "Cancelled" => $"Order {orderNumber} has been cancelled.",
            _ => $"Order {orderNumber} status updated to {status}."
        };
    }
}
