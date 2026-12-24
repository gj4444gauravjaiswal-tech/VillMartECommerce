using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.Shopkeeper.Dtos;
using MyApp.Application.Features.Shopkeeper.Interfaces;
using MyApp.Domain.Entities;
using MyApp.Infrastructure.Persistence;

namespace MyApp.Infrastructure.Repositories
{
    public class ShopkeeperRepository : IShopkeeperRepository
    {
        private readonly AppDbContext _context;
        private readonly DapperDBConFactory _connectionFactory;

        public ShopkeeperRepository(AppDbContext context, DapperDBConFactory connectionFactory)
        {
            _context = context;
            _connectionFactory = connectionFactory;
        }

        public async Task<SpActionResultDto> SaveAsync(ShopkeeperEntity entity, CancellationToken cancellationToken)
        {
            var rows = await _context.Database.SqlQueryRaw<SpActionResultDto>(
                @"EXEC dbo.sp_manageShopkeeper
                    @Action = @Action,
                    @PublicId = @PublicId,
                    @UserId = @UserId,
                    @CompanyName = @CompanyName,
                    @ShopName = @ShopName,
                    @OwnerName = @OwnerName,
                    @Email = @Email,
                    @Phone = @Phone,
                    @GstNumber = @GstNumber,
                    @PanNumber = @PanNumber,
                    @FssaiLicense = @FssaiLicense,
                    @BankAccountName = @BankAccountName,
                    @BankAccountNumber = @BankAccountNumber,
                    @IfscCode = @IfscCode,
                    @LogoUrl = @LogoUrl,
                    @BannerUrl = @BannerUrl,
                    @Address = @Address,
                    @CityId = @CityId,
                    @StateId = @StateId,
                    @CountryId = @CountryId,
                    @Pincode = @Pincode,
                    @DeliveryEtaMinutes = @DeliveryEtaMinutes",
                new SqlParameter("@Action", "UPSERT"),
                new SqlParameter("@PublicId", (object?)entity.Id ?? DBNull.Value),
                new SqlParameter("@UserId", entity.UserId),
                new SqlParameter("@CompanyName", entity.CompanyName),
                new SqlParameter("@ShopName", entity.ShopName),
                new SqlParameter("@OwnerName", entity.OwnerName),
                new SqlParameter("@Email", entity.Email),
                new SqlParameter("@Phone", entity.Phone),
                new SqlParameter("@GstNumber", (object?)entity.GstNumber ?? DBNull.Value),
                new SqlParameter("@PanNumber", (object?)entity.PanNumber ?? DBNull.Value),
                new SqlParameter("@FssaiLicense", (object?)entity.FssaiLicense ?? DBNull.Value),
                new SqlParameter("@BankAccountName", (object?)entity.BankAccountName ?? DBNull.Value),
                new SqlParameter("@BankAccountNumber", (object?)entity.BankAccountNumber ?? DBNull.Value),
                new SqlParameter("@IfscCode", (object?)entity.IfscCode ?? DBNull.Value),
                new SqlParameter("@LogoUrl", (object?)entity.LogoUrl ?? DBNull.Value),
                new SqlParameter("@BannerUrl", (object?)entity.BannerUrl ?? DBNull.Value),
                new SqlParameter("@Address", entity.Address),
                new SqlParameter("@CityId", (object?)entity.CityId ?? DBNull.Value),
                new SqlParameter("@StateId", (object?)entity.StateId ?? DBNull.Value),
                new SqlParameter("@CountryId", (object?)entity.CountryId ?? DBNull.Value),
                new SqlParameter("@Pincode", entity.Pincode),
                new SqlParameter("@DeliveryEtaMinutes", entity.DeliveryEtaMinutes))
                .ToListAsync(cancellationToken);

            return rows.First();
        }

        public async Task<SpActionResultDto> UpdateApprovalAsync(ShopkeeperEntity entity, CancellationToken cancellationToken)
        {
            var rows = await _context.Database.SqlQueryRaw<SpActionResultDto>(
                @"EXEC dbo.sp_manageShopkeeper
                    @Action = @Action,
                    @PublicId = @PublicId,
                    @ApprovalStatus = @ApprovalStatus,
                    @ApprovedBy = @ApprovedBy,
                    @RejectionReason = @RejectionReason,
                    @CommissionPercent = @CommissionPercent",
                new SqlParameter("@Action", "UPDATEAPPROVAL"),
                new SqlParameter("@PublicId", (object?)entity.Id ?? DBNull.Value),
                new SqlParameter("@ApprovalStatus", (object?)entity.ApprovalStatus ?? DBNull.Value),
                new SqlParameter("@ApprovedBy", (object?)entity.ApprovedBy ?? DBNull.Value),
                new SqlParameter("@RejectionReason", (object?)entity.RejectionReason ?? DBNull.Value),
                new SqlParameter("@CommissionPercent", (object?)entity.CommissionPercent ?? DBNull.Value))
                .ToListAsync(cancellationToken);

            return rows.First();
        }

        public async Task<SpActionResultDto> DeleteAsync(ShopkeeperEntity entity, CancellationToken cancellationToken)
        {
            var rows = await _context.Database.SqlQueryRaw<SpActionResultDto>(
                @"EXEC dbo.sp_manageShopkeeper @Action = @Action, @PublicId = @PublicId",
                new SqlParameter("@Action", "DELETE"),
                new SqlParameter("@PublicId", (object?)entity.Id ?? DBNull.Value))
                .ToListAsync(cancellationToken);

            return rows.First();
        }

        public async Task<ShopkeeperResponseDto?> GetByIdOrUserAsync(Guid? id, int? userId, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<ShopkeeperResponseDto>(
                new CommandDefinition(
                    "dbo.sp_manageShopkeeper",
                    new { Action = "GETBYID", PublicId = id, UserId = userId },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken));
        }

        public async Task<List<ShopkeeperResponseDto>> GetAllAsync(ShopkeeperQueryDto query, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            var rows = await connection.QueryAsync<ShopkeeperResponseDto>(
                new CommandDefinition(
                    "dbo.sp_manageShopkeeper",
                    new
                    {
                        Action = "GETALL",
                        query.ApprovalStatus,
                        query.UserId,
                        query.PageNumber,
                        query.PageSize,
                        query.SortOrder,
                        query.SortBy,
                        Search = query.SearchTerm
                    },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken));

            return rows.AsList();
        }

        public async Task<ShopkeeperDashboardDto> GetDashboardAsync(int shopkeeperId, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<ShopkeeperDashboardDto>(
                new CommandDefinition(
                    "SELECT * FROM dbo.fn_GetShopkeeperSummary(@ShopkeeperId)",
                    new { ShopkeeperId = shopkeeperId },
                    cancellationToken: cancellationToken)) ?? new ShopkeeperDashboardDto();
        }

        public async Task<List<ShopkeeperCustomerDto>> GetCustomersAsync(int shopkeeperId, PaginationRequestDto query, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            var rows = await connection.QueryAsync<ShopkeeperCustomerDto>(
                new CommandDefinition(
                    "dbo.sp_manageShopkeeper",
                    new
                    {
                        Action = "GETCUSTOMERS",
                        Id = shopkeeperId,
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
