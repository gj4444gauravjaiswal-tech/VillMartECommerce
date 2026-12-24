namespace MyApp.Domain.Entities
{
    public class CategorySectionEntity
    {
        public Guid? Id { get; set; }
        public string CatSectionTitle { get; set; } = string.Empty;
        public string? CatSectionName { get; set; }
        public int? CatId { get; set; }
        public Guid? CategoryPublicId { get; set; }
        public string? CatSectionImage { get; set; }
        public string? Slug { get; set; }
        public int DisplayOrder { get; set; }
    }
}
