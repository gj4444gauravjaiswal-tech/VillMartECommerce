namespace MyApp.Domain.Entities
{
    public class OrderEntity
    {
        public Guid? Id { get; set; }
        public int? OrderId { get; set; }
        public int UserId { get; set; }
        public int? AddressId { get; set; }
        public int? HubId { get; set; }
        public int? DeliveryPartnerId { get; set; }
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
        public string ItemsJson { get; set; } = "[]";
    }

    public class OrderStatusUpdateEntity
    {
        public Guid? PublicId { get; set; }
        public int? OrderId { get; set; }
        public string OrderStatus { get; set; } = string.Empty;
        public string? Remarks { get; set; }
        public int? DeliveryPartnerId { get; set; }
        public int UpdatedByUserId { get; set; }
        public string UpdatedByRole { get; set; } = string.Empty;
    }
}
