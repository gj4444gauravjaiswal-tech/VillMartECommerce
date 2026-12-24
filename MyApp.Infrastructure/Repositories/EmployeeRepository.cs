
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Features.Employee.Dtos;
using MyApp.Application.Features.Employee.Interfaces;
using MyApp.Domain.Entities;
using MyApp.Infrastructure.Persistence;
using System.Data;
using static Dapper.SqlMapper;

namespace MyApp.Infrastructure.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;
        private readonly DapperDBConFactory _connectionFactory;

        public EmployeeRepository(AppDbContext context, DapperDBConFactory connectionFactory)
        {
            _context = context;
            _connectionFactory = connectionFactory;
        }

        public async Task<EmployeeSpResponseDto> CreateAsync(EmployeeEntity employee)
        {
            try
            {
                var result = await _context.Database
               .SqlQueryRaw<EmployeeSpResponseDto>(
                   @"EXEC dbo.sp_ManageEmployee
                    @Action = @Action, 
                    @Name = @Name, 
                    @Position = @Position, 
                    @Email = @Email,
                    @DateOfBirth = @DateOfBirth, 
                    @PhoneNumber = @PhoneNumber,
                    @City = @City, 
                    @State = @State, 
                    @Country = @Country, 
                    @Address = @Address",
                   new SqlParameter("@Action", "createEmployee"),
                   new SqlParameter("@Name", employee.Name),
                   new SqlParameter("@Position", employee.Position),
                   new SqlParameter("@Email", employee.Email),
                   new SqlParameter("@DateOfBirth", employee.DateOfBirth),
                   new SqlParameter("@PhoneNumber", employee.PhoneNumber),
                   new SqlParameter("@City", employee.City),
                   new SqlParameter("@State", employee.State),
                   new SqlParameter("@Country", employee.Country),
                   new SqlParameter("@Address", (object?)employee.Address ?? DBNull.Value)).ToListAsync();

                return result.First();
            }
            catch(Exception ex)
            {
                throw;
            }
        }

        public async Task<EmployeeSpResponseDto> UpdateAsync(EmployeeEntity employee)
        {
            try
            {
                var result = await _context.Database
               .SqlQueryRaw<EmployeeSpResponseDto>(
                   @"EXEC dbo.sp_ManageEmployee
                    @Action = @Action,
                    @Id = @Id,
                    @Name = @Name, 
                    @Position = @Position, 
                    @Email = @Email,
                    @DateOfBirth = @DateOfBirth, 
                    @PhoneNumber = @PhoneNumber,
                    @City = @City, 
                    @State = @State, 
                    @Country = @Country, 
                    @Address = @Address",
                   new SqlParameter("@Action", "updateEmployee"),
                   new SqlParameter("@Id", employee.Id),
                   new SqlParameter("@Name", employee.Name),
                   new SqlParameter("@Position", employee.Position),
                   new SqlParameter("@Email", employee.Email),
                   new SqlParameter("@DateOfBirth", employee.DateOfBirth),
                   new SqlParameter("@PhoneNumber", employee.PhoneNumber),
                   new SqlParameter("@City", employee.City ?? (object?)DBNull.Value),
                   new SqlParameter("@State", employee.State ?? (object?)DBNull.Value),
                   new SqlParameter("@Country", employee.Country ?? (object?)DBNull.Value),
                   new SqlParameter("@Address", (object?)employee.Address ?? DBNull.Value)
               )
               .ToListAsync();

                return result.First();
            }
            catch(Exception ex)
            {
                throw;
            }
        }

        public async Task<EmployeeSpResponseDto> DeleteAsync(int id)
        {
            var result = await _context.Database
                .SqlQueryRaw<EmployeeSpResponseDto>(
                    "EXEC dbo.sp_ManageEmployee @Action, @Id",
                    new SqlParameter("@Action", "deleteEmployee"),
                    new SqlParameter("@Id", id)
                )
                .ToListAsync();

            return result.First();
        }

        public async Task<EmployeeResponseDto?> GetByIdAsync(int id)
        {
            using var connection = _connectionFactory.CreateConnection();

            var result = await connection.QueryFirstOrDefaultAsync<EmployeeResponseDto>(
                "dbo.sp_ManageEmployee",
                new { Action = "getEmployeeById", Id = id },
                commandType: System.Data.CommandType.StoredProcedure
            );

            return result;
        }

        public async Task<EmployeeListResponseDto> GetAllAsync(GetEmployeesQueryDto query)
        {
            using var connection = _connectionFactory.CreateConnection();

            var rows = (await connection.QueryAsync<EmployeeListRowDto>(
                "dbo.sp_ManageEmployee",
                new
                {
                    Action = "getAllEmployee",
                    query.Search,
                    query.CityId,
                    query.StateId,
                    query.CountryId,
                    query.SortBy,
                    query.SortOrder,
                    query.PageNumber,
                    query.PageSize
                },
                commandType: CommandType.StoredProcedure)).ToList();

            return new EmployeeListResponseDto
            {
                Employees = rows.Cast<EmployeeResponseDto>().ToList(),
                TotalRecords = rows.FirstOrDefault()?.TotalRecords ?? 0,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize
            };
        }

        public async Task<EmployeeSpResponseDto> CreateCommonAsync(EmployeeEntity employee)
        {
            var result = await _context.Database
                .SqlQueryRaw<EmployeeSpResponseDto>(
                @"EXEC dbo.sp_ManageEmployee
                @Action = @Action,
                @Id = @Id,
                @Name = @Name,
                @Position = @Position,
                @Email = @Email,
                @DateOfBirth = @DateOfBirth,
                @PhoneNumber = @PhoneNumber,
                @City = @City,
                @State = @State,
                @Country = @Country,
                @Address = @Address",
                new SqlParameter("@Action", employee.Id > 0 ? "updateEmployee" : "createEmployee"),
                new SqlParameter("@Id", (object?)employee.Id ?? DBNull.Value),
                new SqlParameter("@Name", employee.Name),
                new SqlParameter("@Position", employee.Position),
                new SqlParameter("@Email", employee.Email),
                new SqlParameter("@DateOfBirth", employee.DateOfBirth),
                new SqlParameter("@PhoneNumber", employee.PhoneNumber),
                new SqlParameter("@City", employee.City),
                new SqlParameter("@State", employee.State),
                new SqlParameter("@Country", employee.Country),
                new SqlParameter("@Address", (object?)employee.Address ?? DBNull.Value)).ToListAsync();
            return result.First();
        }
    }
}
