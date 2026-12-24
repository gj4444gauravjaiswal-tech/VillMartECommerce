using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Application.Features.Employee.Dtos
{
    public class EmployeeResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public string Email { get; set; }
        public DateTime DateOfBirth { get; set; }
        public long PhoneNumber { get; set; }
        public string? Address { get; set; }

        public int CityId { get; set; }
        public string? CityName { get; set; }

        public int StateId { get; set; }
        public string? StateName { get; set; }

        public int CountryId { get; set; }
        public string? CountryName { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool Status { get; set; }
    }
}
