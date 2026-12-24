using MyApp.Application.Common.Models;

namespace MyApp.Application.Features.Product.Dtos
{
    public class SaveProductDto
    {
        public Guid? Id { get; set; }
        public int? ShopkeeperId { get; set; }
        public string ProductTitle { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int? ProductCatSec { get; set; }
        public Guid? CatSectionPublicId { get; set; }
        public string? ProductDesc { get; set; }
        public string? Brand { get; set; }
        public string? Unit { get; set; }
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public int StockQuantity { get; set; } = 50;
        public int EtaMinutes { get; set; } = 10;
        public bool IsOrganic { get; set; }
        public bool IsBestSeller { get; set; }
        public bool IsTrending { get; set; }
        public string? HighlightsJson { get; set; }
    }

    public class ProductQueryDto : PaginationRequestDto
    {
        public int? CategoryId { get; set; }
        public Guid? CategoryPublicId { get; set; }
        public int? ProductCatSec { get; set; }
        public Guid? CatSectionPublicId { get; set; }
        public int? ShopkeeperId { get; set; }
        public bool? IsOrganic { get; set; }
        public bool? OnlyDeals { get; set; }
    }

    public class ProductResponseDto
    {
        public int NumericId { get; set; }
        public Guid Id { get; set; }
        public int? ShopkeeperId { get; set; }
        public Guid? ShopkeeperPublicId { get; set; }
        public string? ShopName { get; set; }
        public string ProductTitle { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string? Slug { get; set; }
        public string? Brand { get; set; }
        public string? Unit { get; set; }
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public int? DiscountPercent { get; set; }
        public int StockQuantity { get; set; }
        public int EtaMinutes { get; set; }
        public bool IsOrganic { get; set; }
        public bool IsBestSeller { get; set; }
        public bool IsTrending { get; set; }
        public decimal Rating { get; set; }
        public int ReviewCount { get; set; }
        public int? ProductCatSec { get; set; }
        public Guid? CategorySectionPublicId { get; set; }
        public string? CatSectionTitle { get; set; }
        public string? CatSectionName { get; set; }
        public int? CatId { get; set; }
        public Guid? CategoryPublicId { get; set; }
        public string? CategoryName { get; set; }
        public string? ProductDesc { get; set; }
        public string? ProductImage { get; set; }
        public string? HighlightsJson { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int TotalRecords { get; set; }
    }
}
