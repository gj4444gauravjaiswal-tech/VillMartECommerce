using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Application.Features.Employee.Dtos
{
    public class EmployeeSpResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int? Id { get; set; }
    }
}
