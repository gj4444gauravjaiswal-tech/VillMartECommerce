using MyApp.Application.Features.Employee.Dtos;
using MyApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Application.Features.Employee.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<EmployeeSpResponseDto> CreateAsync(EmployeeEntity employee);
        Task<EmployeeSpResponseDto> UpdateAsync(EmployeeEntity employee);
        Task<EmployeeSpResponseDto> DeleteAsync(int id);
        Task<EmployeeResponseDto?> GetByIdAsync(int id);
        Task<EmployeeListResponseDto> GetAllAsync(GetEmployeesQueryDto query);
        Task<EmployeeSpResponseDto> CreateCommonAsync(EmployeeEntity employee);
    }
}
