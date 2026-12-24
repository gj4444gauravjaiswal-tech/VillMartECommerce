using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.AdminManagement.Dtos;
using MyApp.Application.Features.AdminManagement.Interfaces;
using MyApp.Infrastructure.Persistence;

namespace MyApp.Infrastructure.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly AppDbContext _context;
        private readonly DapperDBConFactory _connectionFactory;

        public AdminRepository(AppDbContext context, DapperDBConFactory connectionFactory)
        {
            _context = context;
            _connectionFactory = connectionFactory;
        }

        public async Task<AdminDashboardDto> GetDashboardAsync(CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<AdminDashboardDto>(
                new CommandDefinition(
                    "dbo.sp_manageAdmin",
                    new { Action = "GETDASHBOARD" },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken)) ?? new AdminDashboardDto();
        }

        public async Task<List<AdminUserDto>> GetUsersAsync(AdminUserQueryDto query, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            var rows = await connection.QueryAsync<AdminUserDto>(
                new CommandDefinition(
                    "dbo.sp_manageAdmin",
                    new
                    {
                        Action = "GETUSERS",
                        query.RoleName,
                        query.Status,
                        query.PageNumber,
                        query.PageSize,
                        Search = query.SearchTerm
                    },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken));

            return rows.AsList();
        }

        public async Task<SpActionResultDto> ToggleUserStatusAsync(int userId, bool? status, CancellationToken cancellationToken)
        {
            var rows = await _context.Database.SqlQueryRaw<SpActionResultDto>(
                @"EXEC dbo.sp_manageAdmin @Action = @Action, @UserId = @UserId, @Status = @Status",
                new SqlParameter("@Action", "TOGGLEUSERSTATUS"),
                new SqlParameter("@UserId", userId),
                new SqlParameter("@Status", (object?)status ?? DBNull.Value))
                .ToListAsync(cancellationToken);

            return rows.First();
        }

        public async Task<SpActionResultDto> UpdateUserRoleAsync(int userId, string roleName, CancellationToken cancellationToken)
        {
            var rows = await _context.Database.SqlQueryRaw<SpActionResultDto>(
                @"EXEC dbo.sp_manageAdmin @Action = @Action, @UserId = @UserId, @RoleName = @RoleName",
                new SqlParameter("@Action", "UPDATEROLE"),
                new SqlParameter("@UserId", userId),
                new SqlParameter("@RoleName", roleName))
                .ToListAsync(cancellationToken);

            return rows.First();
        }

        public async Task<List<DeliveryPartnerDto>> GetDeliveryPartnersAsync(CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            var rows = await connection.QueryAsync<DeliveryPartnerDto>(
                new CommandDefinition(
                    "dbo.sp_manageAdmin",
                    new { Action = "GETDELIVERYPARTNERS" },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken));

            return rows.AsList();
        }

        public async Task<List<AdminCommissionLedgerDto>> GetCommissionLedgerAsync(PaginationRequestDto query, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            var rows = await connection.QueryAsync<AdminCommissionLedgerDto>(
                new CommandDefinition(
                    "dbo.sp_manageAdmin",
                    new
                    {
                        Action = "GETCOMMISSIONS",
                        query.PageNumber,
                        query.PageSize,
                        Search = query.SearchTerm
                    },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken));

            return rows.AsList();
        }
    }
}
