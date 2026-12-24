using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Application.Features.Employee.Dtos
{
    public class EmployeeListResponseDto
    {
        public List<EmployeeResponseDto> Employees { get; set; } = new();
        public int TotalRecords { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
