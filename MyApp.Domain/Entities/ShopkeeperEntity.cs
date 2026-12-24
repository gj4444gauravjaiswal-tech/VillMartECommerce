namespace MyApp.Domain.Entities
{
    public class ShopkeeperEntity
    {
        public Guid? Id { get; set; }
        public int UserId { get; set; }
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
        public string? LogoUrl { get; set; }
        public string? BannerUrl { get; set; }
        public string Address { get; set; } = string.Empty;
        public int? CityId { get; set; }
        public int? StateId { get; set; }
        public int? CountryId { get; set; }
        public string Pincode { get; set; } = string.Empty;
        public int DeliveryEtaMinutes { get; set; } = 10;
        public string? ApprovalStatus { get; set; }
        public int? ApprovedBy { get; set; }
        public string? RejectionReason { get; set; }
        public decimal? CommissionPercent { get; set; }
    }
}
