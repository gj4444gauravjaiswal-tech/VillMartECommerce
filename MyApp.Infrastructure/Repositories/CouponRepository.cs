using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.Coupon.Dtos;
using MyApp.Application.Features.Coupon.Interfaces;
using MyApp.Domain.Entities;
using MyApp.Infrastructure.Persistence;

namespace MyApp.Infrastructure.Repositories
{
    public class CouponRepository : ICouponRepository
    {
        private readonly AppDbContext _context;
        private readonly DapperDBConFactory _connectionFactory;

        public CouponRepository(AppDbContext context, DapperDBConFactory connectionFactory)
        {
            _context = context;
            _connectionFactory = connectionFactory;
        }

        public async Task<SpActionResultDto> SaveAsync(CouponEntity entity, CancellationToken cancellationToken)
        {
            var rows = await _context.Database.SqlQueryRaw<SpActionResultDto>(
                @"EXEC dbo.sp_manageCoupon
                    @Action = @Action,
                    @PublicId = @PublicId,
                    @ShopkeeperId = @ShopkeeperId,
                    @Code = @Code,
                    @Title = @Title,
                    @Description = @Description,
                    @DiscountType = @DiscountType,
                    @DiscountValue = @DiscountValue,
                    @MinOrderAmount = @MinOrderAmount,
                    @MaxDiscountAmount = @MaxDiscountAmount,
                    @UsageLimit = @UsageLimit,
                    @ValidFrom = @ValidFrom,
                    @ValidTo = @ValidTo,
                    @IsActive = @IsActive",
                new SqlParameter("@Action", "UPSERT"),
                new SqlParameter("@PublicId", (object?)entity.Id ?? DBNull.Value),
                new SqlParameter("@ShopkeeperId", (object?)entity.ShopkeeperId ?? DBNull.Value),
                new SqlParameter("@Code", entity.Code),
                new SqlParameter("@Title", entity.Title),
                new SqlParameter("@Description", (object?)entity.Description ?? DBNull.Value),
                new SqlParameter("@DiscountType", entity.DiscountType),
                new SqlParameter("@DiscountValue", entity.DiscountValue),
                new SqlParameter("@MinOrderAmount", entity.MinOrderAmount),
                new SqlParameter("@MaxDiscountAmount", (object?)entity.MaxDiscountAmount ?? DBNull.Value),
                new SqlParameter("@UsageLimit", (object?)entity.UsageLimit ?? DBNull.Value),
                new SqlParameter("@ValidFrom", (object?)entity.ValidFrom ?? DBNull.Value),
                new SqlParameter("@ValidTo", (object?)entity.ValidTo ?? DBNull.Value),
                new SqlParameter("@IsActive", entity.IsActive))
                .ToListAsync(cancellationToken);

            return rows.First();
        }

        public async Task<SpActionResultDto> DeleteAsync(CouponEntity entity, CancellationToken cancellationToken)
        {
            var rows = await _context.Database.SqlQueryRaw<SpActionResultDto>(
                @"EXEC dbo.sp_manageCoupon @Action = @Action, @PublicId = @PublicId",
                new SqlParameter("@Action", "DELETE"),
                new SqlParameter("@PublicId", (object?)entity.Id ?? DBNull.Value))
                .ToListAsync(cancellationToken);

            return rows.First();
        }

        public async Task<CouponResponseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<CouponResponseDto>(
                new CommandDefinition(
                    "dbo.sp_manageCoupon",
                    new { Action = "GETBYID", PublicId = id },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken));
        }

        public async Task<List<CouponResponseDto>> GetAllAsync(CouponQueryDto query, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            var rows = await connection.QueryAsync<CouponResponseDto>(
                new CommandDefinition(
                    "dbo.sp_manageCoupon",
                    new
                    {
                        Action = "GETALL",
                        query.ShopkeeperId,
                        query.PageNumber,
                        query.PageSize,
                        Search = query.SearchTerm
                    },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken));

            return rows.AsList();
        }

        public async Task<CouponResponseDto?> ValidateCodeAsync(string code, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<CouponResponseDto>(
                new CommandDefinition(
                    "dbo.sp_manageCoupon",
                    new { Action = "VALIDATE", Code = code },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken));
        }
    }
}
