
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.Employee.Dtos;
using MyApp.Application.Features.Employee.Interfaces;
using System.Security.AccessControl;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace MyAPP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpPost("Create-Employee")]
        public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeDto dto)
        {
            try
            {
                var result = await _employeeService.CreateAsync(dto);
                if(result.Id != null)
                {
                    return Ok(ApiResponse<EmployeeSpResponseDto>.Ok(result, result.Message));
                }
                else
                {
                    return Ok(ApiResponse<EmployeeSpResponseDto>.Ok(result, result.Message));
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.Fail(500, $"Employee Not Found: {ex.Message}"));
            }
        }

        [HttpPut("Update-Employee")]
        public async Task<IActionResult> UpdateEmployee(int id, SaveEmployeeDto dto)
        {
            try
            {
                var result = await _employeeService.UpdateAsync(id, dto);

                if (result.Success == false)
                {
                    return NotFound(ApiResponse<object>.Fail(404, "Employee not Updated."));
                }
                return Ok(ApiResponse<object>.Ok(200, "Employee updated successfully."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(500, $"An error occurred: {ex.Message}"));
            }
        }

        [HttpGet("Get-All-Employee")]
        public async Task<IActionResult> GetAllEmployees([FromQuery] GetEmployeesQueryDto query)
        {
            try
            {
                var result = await _employeeService.GetAllAsync(query);
                return Ok(ApiResponse<object>.Ok(result, "Employees retrieved successfully."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(500, $"An error occurred while retrieving employees: {ex.Message}"));
            }
        }

        [HttpGet("Get-Employee-ById")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            try
            {
                var result = await _employeeService.GetByIdAsync(id);

                if (result == null)
                {
                    return NotFound(ApiResponse<object>.Fail(404, "Employee not found."));
                }
                return Ok(ApiResponse<object>.Ok(result, "Employee retrieved successfully."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(500, $"An error occurred while retrieving the employee: {ex.Message}"));
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("Delete-Employee")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            try
            {
                var result = await _employeeService.DeleteAsync(id);

                if (result == null)
                {
                    return NotFound(ApiResponse<object>.Fail(404, "Employee not found."));
                }
                return Ok(ApiResponse<object>.Ok(result, "Employee deleted successfully."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(500, $"An error occurred while deleting the employee: {ex.Message}"));
            }
        }

        [HttpPost("Combo-work-API")]
        public async Task<IActionResult> ComboMethod(CommonEmpDto dto)
        {
            try
            {
                if(dto.Id.Value > 0)
                {
                    var res = await _employeeService.UpdateCommonAsync(dto);
                    return Ok(ApiResponse<object>.Ok(res, "Employee Updated Successfully"));
                }
                var result = await _employeeService.CreateCommonAsync(dto);
                return Ok(ApiResponse<object>.Ok(result, "Employee Created Successfully"));
            }
            catch(Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(500, $"An Error Occured : {ex.Message}"));
            }
        }
    }
}
