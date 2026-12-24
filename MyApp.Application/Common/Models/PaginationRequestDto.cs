namespace MyApp.Application.Common.Models
{
    public class PaginationRequestDto
    {
        public Guid? Id { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SearchTerm { get; set; }
        public string? SortBy { get; set; } = "CreatedAt";
        public string? SortOrder { get; set; } = "DESC";
    }
}
