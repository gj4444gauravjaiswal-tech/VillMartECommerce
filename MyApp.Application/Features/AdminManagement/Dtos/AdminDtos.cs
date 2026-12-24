using MyApp.Application.Common.Models;

namespace MyApp.Application.Features.AdminManagement.Dtos
{
    public class AdminDashboardDto
    {
        public int TotalUsers { get; set; }
        public int TotalShopkeepers { get; set; }
        public int PendingShopkeepers { get; set; }
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public int ActiveOrders { get; set; }
        public decimal GrossRevenue { get; set; }
        public decimal TotalAdminCommission { get; set; }
        public decimal TotalShopkeeperEarnings { get; set; }
        public int TotalDeliveryPartners { get; set; }
    }

    public class AdminCommissionLedgerDto
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string OrderStatus { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty;
        public int? ShopkeeperId { get; set; }
        public string ShopName { get; set; } = string.Empty;
        public string ProductTitle { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
        public decimal CommissionPercent { get; set; }
        public decimal AdminCommissionAmount { get; set; }
        public decimal ShopkeeperNetAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public int TotalRecords { get; set; }
    }

    public class AdminUserQueryDto : PaginationRequestDto
    {
        public string? RoleName { get; set; }
        public bool? Status { get; set; }
    }

    public class AdminUserDto
    {
        public int Id { get; set; }
        public Guid PublicId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? UserProfile { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public bool Status { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? ShopName { get; set; }
        public string? ShopApprovalStatus { get; set; }
        public int TotalOrders { get; set; }
        public int TotalRecords { get; set; }
    }

    public class UpdateAdminUserDto
    {
        public int UserId { get; set; }
        public string? RoleName { get; set; }
        public bool? Status { get; set; }
    }

    public class DeliveryPartnerDto
    {
        public int Id { get; set; }
        public Guid PublicId { get; set; }
        public int? UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string VehicleType { get; set; } = string.Empty;
        public string? VehicleNumber { get; set; }
        public int? HubId { get; set; }
        public string? HubName { get; set; }
        public bool IsAvailable { get; set; }
        public bool IsVerified { get; set; }
        public decimal Rating { get; set; }
        public int ActiveDeliveries { get; set; }
        public int TotalRecords { get; set; }
    }
}
