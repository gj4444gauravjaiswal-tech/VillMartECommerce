namespace MyApp.Application.Common.Models
{
    public class SpActionResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int? Id { get; set; }
        public Guid? PublicId { get; set; }
        public string? OrderNumber { get; set; }
    }
}
