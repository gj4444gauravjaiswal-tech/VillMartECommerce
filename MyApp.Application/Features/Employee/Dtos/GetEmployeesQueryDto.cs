using System.ComponentModel.DataAnnotations;

namespace MyApp.Application.Features.Employee.Dtos
{
    /// <summary>All query-string options of the "get all employees" API.</summary>
    public class GetEmployeesQueryDto
    {
        [MaxLength(200, ErrorMessage = "Search text can be at most 200 characters.")]
        public string? Search { get; set; }

        public int? CityId { get; set; }
        public int? StateId { get; set; }
        public int? CountryId { get; set; }

        // name, position, email, dateOfBirth, createdAt, cityName, countryName (anything else = id)
        [MaxLength(30)]
        public string? SortBy { get; set; }

        [RegularExpression("^(?i)(asc|desc)$", ErrorMessage = "SortOrder must be 'asc' or 'desc'.")]
        public string? SortOrder { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "PageNumber must be 1 or more.")]
        public int PageNumber { get; set; } = 1;

        [Range(1, 100, ErrorMessage = "PageSize must be between 1 and 100.")]
        public int PageSize { get; set; } = 10;
    }
}