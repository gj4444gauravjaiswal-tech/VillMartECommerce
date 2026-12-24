using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.UserAddress.Dtos;
using MyApp.Application.Features.UserAddress.Interfaces;
using MyApp.Domain.Entities;
using MyApp.Infrastructure.Persistence;

namespace MyApp.Infrastructure.Repositories
{
    public class UserAddressRepository : IUserAddressRepository
    {
        private readonly AppDbContext _context;
        private readonly DapperDBConFactory _connectionFactory;

        public UserAddressRepository(AppDbContext context, DapperDBConFactory connectionFactory)
        {
            _context = context;
            _connectionFactory = connectionFactory;
        }

        public async Task<SpActionResultDto> SaveAsync(UserAddressEntity entity, CancellationToken cancellationToken)
        {
            var rows = await _context.Database.SqlQueryRaw<SpActionResultDto>(
                @"EXEC dbo.sp_manageUserAddress
                    @Action = @Action,
                    @PublicId = @PublicId,
                    @UserId = @UserId,
                    @Label = @Label,
                    @RecipientName = @RecipientName,
                    @Phone = @Phone,
                    @Street = @Street,
                    @Landmark = @Landmark,
                    @City = @City,
                    @State = @State,
                    @Pincode = @Pincode,
                    @IsDefault = @IsDefault",
                new SqlParameter("@Action", "UPSERT"),
                new SqlParameter("@PublicId", (object?)entity.Id ?? DBNull.Value),
                new SqlParameter("@UserId", entity.UserId),
                new SqlParameter("@Label", entity.Label),
                new SqlParameter("@RecipientName", entity.RecipientName),
                new SqlParameter("@Phone", entity.Phone),
                new SqlParameter("@Street", entity.Street),
                new SqlParameter("@Landmark", (object?)entity.Landmark ?? DBNull.Value),
                new SqlParameter("@City", entity.City),
                new SqlParameter("@State", (object?)entity.State ?? DBNull.Value),
                new SqlParameter("@Pincode", entity.Pincode),
                new SqlParameter("@IsDefault", entity.IsDefault))
                .ToListAsync(cancellationToken);

            return rows.First();
        }

        public async Task<SpActionResultDto> DeleteAsync(UserAddressEntity entity, CancellationToken cancellationToken)
        {
            var rows = await _context.Database.SqlQueryRaw<SpActionResultDto>(
                @"EXEC dbo.sp_manageUserAddress @Action = @Action, @PublicId = @PublicId, @UserId = @UserId",
                new SqlParameter("@Action", "DELETE"),
                new SqlParameter("@PublicId", (object?)entity.Id ?? DBNull.Value),
                new SqlParameter("@UserId", entity.UserId))
                .ToListAsync(cancellationToken);

            return rows.First();
        }

        public async Task<UserAddressResponseDto?> GetByIdAsync(Guid id, int userId, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<UserAddressResponseDto>(
                new CommandDefinition(
                    "dbo.sp_manageUserAddress",
                    new { Action = "GETBYID", PublicId = id, UserId = userId },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken));
        }

        public async Task<List<UserAddressResponseDto>> GetAllAsync(int userId, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            var rows = await connection.QueryAsync<UserAddressResponseDto>(
                new CommandDefinition(
                    "dbo.sp_manageUserAddress",
                    new { Action = "GETALL", UserId = userId },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken));

            return rows.AsList();
        }
    }
}
