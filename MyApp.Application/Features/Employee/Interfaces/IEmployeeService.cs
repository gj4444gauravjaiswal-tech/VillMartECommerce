using MyApp.Application.Features.Employee.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Application.Features.Employee.Interfaces
{
    public interface IEmployeeService
    {
        Task<EmployeeSpResponseDto> CreateAsync(CreateEmployeeDto dto);
        Task<EmployeeSpResponseDto> UpdateAsync(int id, SaveEmployeeDto dto);
        Task<EmployeeSpResponseDto> DeleteAsync(int id);
        Task<EmployeeResponseDto?> GetByIdAsync(int id);
        Task<EmployeeListResponseDto> GetAllAsync(GetEmployeesQueryDto query);
        Task<EmployeeSpResponseDto> CreateCommonAsync(CommonEmpDto dto);
        Task<EmployeeSpResponseDto> UpdateCommonAsync(CommonEmpDto dto);
    }
}
