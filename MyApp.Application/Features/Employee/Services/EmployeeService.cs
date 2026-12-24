
using Microsoft.Extensions.Logging;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.Employee.Dtos;
using MyApp.Application.Features.Employee.Interfaces;
using MyApp.Domain.Entities;

namespace MyApp.Application.Features.Employee.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;
        private readonly ILogger<EmployeeService> _logger;

        public EmployeeService(IEmployeeRepository repository,ILogger<EmployeeService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<EmployeeSpResponseDto> CreateAsync(CreateEmployeeDto dto)
        {
            try
            {
                var employee = new EmployeeEntity
                {
                    Name = dto.Name,
                    Position = dto.Position,
                    Email = dto.Email,
                    DateOfBirth = dto.DateOfBirth,
                    PhoneNumber = dto.PhoneNumber,
                    City = dto.City,
                    State = dto.State,
                    Country = dto.Country,
                    Address = dto.Address
                };

                return await _repository.CreateAsync(employee);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating employee");
                throw;
            }
        }

        public async Task<EmployeeSpResponseDto> UpdateAsync(int id, SaveEmployeeDto dto)
        {
            try
            {
                var employee = new EmployeeEntity
                {
                    Id = id,
                    Name = dto.Name,
                    Position = dto.Position,
                    Email = dto.Email,
                    DateOfBirth = dto.DateOfBirth,
                    PhoneNumber = dto.PhoneNumber,
                    City = dto.City,
                    State = dto.State,
                    Country = dto.Country,
                    Address = dto.Address
                };

                return await _repository.UpdateAsync(employee);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating employee with Id {Id}", id);
                throw;
            }
        }

        public async Task<EmployeeSpResponseDto> DeleteAsync(int id)
        {
            try
            {
                return await _repository.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting employee with Id {Id}", id);
                throw;
            }
        }

        public async Task<EmployeeResponseDto?> GetByIdAsync(int id)
        {
            try
            {
                return await _repository.GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while getting employee with Id {Id}", id);
                throw;
            }
        }

        public async Task<EmployeeListResponseDto> GetAllAsync(GetEmployeesQueryDto query)
        {
            try
            {
                return await _repository.GetAllAsync(query);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while getting employees");
                throw;
            }
        }

        public async Task<EmployeeSpResponseDto> CreateCommonAsync(CommonEmpDto dto)
        {
            try
            {
                var employee = new EmployeeEntity
                {
                    Name = dto.Name,
                    Position = dto.Position,
                    Email = dto.Email,
                    DateOfBirth = dto.DateOfBirth,
                    PhoneNumber = dto.PhoneNumber,
                    City = dto.City,
                    State = dto.State,
                    Country = dto.Country,
                    Address = dto.Address
                };

                var result = await _repository.CreateCommonAsync(employee);
                if (!result.Success)
                    throw new AppException(result.Message, 400);

                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<EmployeeSpResponseDto> UpdateCommonAsync(CommonEmpDto dto)
        {
            try
            {
                var employee = new EmployeeEntity
                {
                    Id = dto.Id,
                    Name = dto.Name,
                    Position = dto.Position,
                    Email = dto.Email,
                    DateOfBirth = dto.DateOfBirth,
                    PhoneNumber = dto.PhoneNumber,
                    City = dto.City,
                    State = dto.State,
                    Country = dto.Country,
                    Address = dto.Address
                };

                var result = await _repository.CreateCommonAsync(employee);
                if (!result.Success)
                    throw new AppException(result.Message, 400);

                return result;
            }
            catch(Exception ex)
            {
                throw;
            }
        }
    }
}
