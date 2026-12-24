namespace MyApp.Domain.Entities
{
    public class ProductEntity
    {
        public Guid? Id { get; set; }
        public int? ShopkeeperId { get; set; }
        public string ProductTitle { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int? ProductCatSec { get; set; }
        public Guid? CatSectionPublicId { get; set; }
        public string? ProductDesc { get; set; }
        public string? ProductImage { get; set; }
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
}
