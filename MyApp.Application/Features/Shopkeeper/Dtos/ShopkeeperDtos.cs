using MyApp.Application.Common.Models;

namespace MyApp.Application.Features.Shopkeeper.Dtos
{
    public class SaveShopkeeperDto
    {
        public Guid? Id { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string ShopName { get; set; } = string.Empty;
        public string OwnerName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? GstNumber { get; set; }
        public string? PanNumber { get; set; }
        public string? FssaiLicense { get; set; }
        public string? BankAccountName { get; set; }
        public string? BankAccountNumber { get; set; }
        public string? IfscCode { get; set; }
        public string Address { get; set; } = string.Empty;
        public int? CityId { get; set; }
        public int? StateId { get; set; }
        public int? CountryId { get; set; }
        public string Pincode { get; set; } = string.Empty;
        public int DeliveryEtaMinutes { get; set; } = 10;
    }

    public class ShopkeeperApprovalDto
    {
        public Guid Id { get; set; }
        public string ApprovalStatus { get; set; } = "Approved";
        public string? RejectionReason { get; set; }
        public decimal? CommissionPercent { get; set; }
    }

    public class ShopkeeperQueryDto : PaginationRequestDto
    {
        public string? ApprovalStatus { get; set; }
        public int? UserId { get; set; }
    }

    public class ShopkeeperResponseDto
    {
        public int NumericId { get; set; }
        public Guid Id { get; set; }
        public int UserId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string ShopName { get; set; } = string.Empty;
        public string? Slug { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? GstNumber { get; set; }
        public string? PanNumber { get; set; }
        public string? FssaiLicense { get; set; }
        public string? BankAccountName { get; set; }
        public string? BankAccountNumber { get; set; }
        public string? IfscCode { get; set; }
        public string? LogoUrl { get; set; }
        public string? BannerUrl { get; set; }
        public string Address { get; set; } = string.Empty;
        public int? CityId { get; set; }
        public string? CityName { get; set; }
        public int? StateId { get; set; }
        public string? StateName { get; set; }
        public int? CountryId { get; set; }
        public string? CountryName { get; set; }
        public string Pincode { get; set; } = string.Empty;
        public string ApprovalStatus { get; set; } = string.Empty;
        public DateTime? ApprovedAt { get; set; }
        public string? RejectionReason { get; set; }
        public decimal CommissionPercent { get; set; }
        public decimal Rating { get; set; }
        public int DeliveryEtaMinutes { get; set; }
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public DateTime CreatedAt { get; set; }
        public int TotalRecords { get; set; }
    }

    public class ShopkeeperDashboardDto
    {
        public int TotalProducts { get; set; }
        public int LowStockProducts { get; set; }
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public decimal GrossSales { get; set; }
        public decimal AdminCommissionDeducted { get; set; }
        public decimal TotalRevenue { get; set; }
        public int ActiveCoupons { get; set; }
    }

    public class ShopkeeperCustomerDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public int OrderCount { get; set; }
        public decimal TotalSpent { get; set; }
        public DateTime LastOrderAt { get; set; }
        public int TotalRecords { get; set; }
    }
}
