using MyApp.Application.Common.Models;

namespace MyApp.Application.Features.Order.Dtos
{
    public class OrderItemInputDto
    {
        public int? ProductId { get; set; }
        public int? VariantId { get; set; }
        public int? ShopkeeperId { get; set; }
        public string ProductTitle { get; set; } = string.Empty;
        public string? VariantLabel { get; set; }
        public string? ProductImage { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; } = 1;
    }

    public class SaveOrderDto
    {
        public Guid? Id { get; set; }
        public int? OrderId { get; set; }
        public int? AddressId { get; set; }
        public int? HubId { get; set; }
        public string ShippingName { get; set; } = string.Empty;
        public string ShippingPhone { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
        public string ShippingCity { get; set; } = string.Empty;
        public string ShippingPincode { get; set; } = string.Empty;
        public string DeliverySlot { get; set; } = "Express";
        public int EtaMinutes { get; set; } = 10;
        public string? CouponCode { get; set; }
        public string PaymentMethod { get; set; } = "Razorpay";
        public string? Notes { get; set; }
        public List<OrderItemInputDto> Items { get; set; } = new();

        // Used when updating order status via Save-Order
        public string? OrderStatus { get; set; }
        public string? Remarks { get; set; }
        public int? DeliveryPartnerId { get; set; }
    }

    public class OrderQueryDto : PaginationRequestDto
    {
        public int? UserId { get; set; }
        public int? ShopkeeperId { get; set; }
        public int? DeliveryPartnerId { get; set; }
        public string? OrderStatus { get; set; }
    }

    public class OrderItemDto
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int? ProductId { get; set; }
        public int? ShopkeeperId { get; set; }
        public string ProductTitle { get; set; } = string.Empty;
        public string? VariantLabel { get; set; }
        public string? ProductImage { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal { get; set; }
        public decimal CommissionPercent { get; set; }
        public decimal AdminCommissionAmount { get; set; }
        public decimal ShopkeeperNetAmount { get; set; }
        public string ItemStatus { get; set; } = string.Empty;
    }

    public class OrderStatusHistoryDto
    {
        public long Id { get; set; }
        public int OrderId { get; set; }
        public string OrderStatus { get; set; } = string.Empty;
        public string? Remarks { get; set; }
        public string? UpdatedByRole { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class OrderResponseDto
    {
        public int Id { get; set; }
        public Guid PublicId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerEmail { get; set; }
        public string ShippingName { get; set; } = string.Empty;
        public string ShippingPhone { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
        public string ShippingCity { get; set; } = string.Empty;
        public string ShippingPincode { get; set; } = string.Empty;
        public string DeliverySlot { get; set; } = string.Empty;
        public int EtaMinutes { get; set; }
        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal HandlingFee { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AdminCommissionTotal { get; set; }
        public decimal ShopkeeperNetTotal { get; set; }
        public string? CouponCode { get; set; }
        public string OrderStatus { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty;
        public int? DeliveryPartnerId { get; set; }
        public string? DeliveryPartnerName { get; set; }
        public string? DeliveryPartnerPhone { get; set; }
        public int? HubId { get; set; }
        public string? HubName { get; set; }
        public int ItemCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();
        public List<OrderStatusHistoryDto> StatusHistory { get; set; } = new();
        public int TotalRecords { get; set; }
    }
}
