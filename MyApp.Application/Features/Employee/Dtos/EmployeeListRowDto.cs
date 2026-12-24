namespace MyApp.Application.Features.Employee.Dtos
{
    /// <summary>
    /// One row returned by getAllEmployee: the normal employee columns
    /// plus TotalRecords (the same number on every row).
    /// Used only inside the repository; the API response does not contain it per row.
    /// </summary>
    public class EmployeeListRowDto : EmployeeResponseDto
    {
        public int TotalRecords { get; set; }
    }
}