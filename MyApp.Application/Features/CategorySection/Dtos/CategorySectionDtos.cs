using MyApp.Application.Common.Models;

namespace MyApp.Application.Features.CategorySection.Dtos
{
    public class SaveCategorySectionDto
    {
        public Guid? Id { get; set; }
        public string CatSectionTitle { get; set; } = string.Empty;
        public string? CatSectionName { get; set; }
        public int? CatId { get; set; }
        public Guid? CategoryPublicId { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class CategorySectionQueryDto : PaginationRequestDto
    {
        public int? CatId { get; set; }
        public Guid? CategoryPublicId { get; set; }
    }

    public class CategorySectionResponseDto
    {
        public int IdNumeric { get; set; }
        public Guid Id { get; set; }
        public string CatSectionTitle { get; set; } = string.Empty;
        public string? CatSectionName { get; set; }
        public int? CatId { get; set; }
        public Guid? CategoryPublicId { get; set; }
        public string? CategoryName { get; set; }
        public string? CatSectionImage { get; set; }
        public string? Slug { get; set; }
        public int DisplayOrder { get; set; }
        public int ProductCount { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int TotalRecords { get; set; }
    }
}
