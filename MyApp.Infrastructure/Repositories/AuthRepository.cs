using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Features.Auth.Dtos;
using MyApp.Application.Features.Auth.Interfaces;
using MyApp.Domain.Entities;
using MyApp.Infrastructure.Persistence;
using System.Data;

namespace MyApp.Infrastructure.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext _context;
        private readonly DapperDBConFactory _connectionFactory;

        public AuthRepository(AppDbContext context, DapperDBConFactory connectionFactory)
        {
            _context = context;
            _connectionFactory = connectionFactory;
        }

        // WRITES  ->  EF Core + stored procedure
        public async Task<AuthSpResponseDto> RegisterAsync(UserEntity user)
        {
            return await ExecuteWriteSpAsync(
                "registerUser",
                fullName: user.FullName,
                email: user.Email,
                passwordHash: user.PasswordHash,
                userProfile: user.UserProfile,
                phoneNumber: user.PhoneNumber,
                roleName: user.RoleName,
                deviceToken: user.DeviceToken,
                platform: "Web");
        }

        public async Task<AuthSpResponseDto> UpdateProfileAsync(int userId, string fullName, string? phoneNumber, string? userProfile)
        {
            return await ExecuteWriteSpAsync(
                "updateProfile",
                id: userId,
                fullName: fullName,
                phoneNumber: phoneNumber,
                userProfile: userProfile);
        }

        public async Task RecordLoginFailureAsync(int userId)
        {
            await ExecuteWriteSpAsync("recordLoginFailure", id: userId);
        }

        public async Task RecordLoginSuccessAsync(int userId)
        {
            await ExecuteWriteSpAsync("recordLoginSuccess", id: userId);
        }

        public async Task SaveRefreshTokenAsync(int userId, string tokenHash, DateTime expiresAt, string? ipAddress)
        {
            await ExecuteWriteSpAsync("saveRefreshToken",
                id: userId,
                tokenHash: tokenHash,
                expiresAt: expiresAt,
                createdByIp: ipAddress);
        }

        public async Task<bool> RevokeRefreshTokenAsync(string tokenHash, string? newTokenHash)
        {
            var result = await ExecuteWriteSpAsync("revokeRefreshToken",
                tokenHash: tokenHash,
                newTokenHash: newTokenHash);

            return result.Success;
        }

        public async Task RevokeAllUserTokensAsync(int userId)
        {
            await ExecuteWriteSpAsync("revokeAllUserTokens", id: userId);
        }

        public Task<AuthSpResponseDto> CreatePasswordResetAsync(string email, string tokenHash, DateTime expiresAt)
        {
            return ExecuteWriteSpAsync("createPasswordReset",
                email: email,
                tokenHash: tokenHash,
                expiresAt: expiresAt);
        }

        public Task<AuthSpResponseDto> ResetPasswordAsync(string tokenHash, string newPasswordHash)
        {
            return ExecuteWriteSpAsync("resetPassword",
                tokenHash: tokenHash,
                passwordHash: newPasswordHash);
        }

        public Task<AuthSpResponseDto> UpdatePasswordAsync(int userId, string newPasswordHash)
        {
            return ExecuteWriteSpAsync("updatePassword",
                id: userId,
                passwordHash: newPasswordHash);
        }

        // READS  ->  Dapper + stored procedure
        public async Task<AuthUserDto?> GetUserByEmailAsync(string email)
        {
            using var connection = _connectionFactory.CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<AuthUserDto>(
                "dbo.sp_ManageAuth",
                new { Action = "getUserByEmail", Email = email },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<AuthUserDto?> GetUserByIdAsync(int id)
        {
            using var connection = _connectionFactory.CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<AuthUserDto>(
                "dbo.sp_ManageAuth",
                new { Action = "getUserById", Id = id },
                commandType: CommandType.StoredProcedure);
        }


        public async Task<RefreshTokenRecordDto?> GetRefreshTokenAsync(string tokenHash)
        {
            using var connection = _connectionFactory.CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<RefreshTokenRecordDto>(
                "dbo.sp_ManageAuth",
                new { Action = "getRefreshToken", TokenHash = tokenHash },
                commandType: CommandType.StoredProcedure);
        }

        // one place that calls sp_ManageAuth for every write action
        // (parameters that an action does not need are sent as NULL)
        private async Task<AuthSpResponseDto> ExecuteWriteSpAsync(string action, int? id = null, string? fullName = null, string? email = null, string? passwordHash = null, string? userProfile = null, string? phoneNumber = null, string? roleName = null, string? tokenHash = null, string? newTokenHash = null, DateTime? expiresAt = null, string? deviceToken = null, string? platform = null,
            string? createdByIp = null)
        {
            var result = await _context.Database
                .SqlQueryRaw<AuthSpResponseDto>(
                    @"EXEC dbo.sp_ManageAuth
                        @Action = @Action,
                        @Id = @Id,
                        @FullName = @FullName,
                        @Email = @Email,
                        @PasswordHash = @PasswordHash,
                        @UserProfile = @UserProfile,
                        @PhoneNumber = @PhoneNumber,
                        @RoleName = @RoleName,
                        @TokenHash = @TokenHash,
                        @NewTokenHash = @NewTokenHash,
                        @DeviceToken = @DeviceToken,
                        @Platform = @Platform,
                        @ExpiresAt = @ExpiresAt,
                        @CreatedByIp = @CreatedByIp",
                    new SqlParameter("@Action", action),
                    new SqlParameter("@Id", (object?)id ?? DBNull.Value),
                    new SqlParameter("@FullName", (object?)fullName ?? DBNull.Value),
                    new SqlParameter("@Email", (object?)email ?? DBNull.Value),
                    new SqlParameter("@PasswordHash", (object?)passwordHash ?? DBNull.Value),
                    new SqlParameter("@UserProfile", (object?)userProfile ?? DBNull.Value),
                    new SqlParameter("@PhoneNumber", (object?)phoneNumber ?? DBNull.Value),
                    new SqlParameter("@RoleName", (object?)roleName ?? DBNull.Value),
                    new SqlParameter("@TokenHash", (object?)tokenHash ?? DBNull.Value),
                    new SqlParameter("@NewTokenHash", (object?)newTokenHash ?? DBNull.Value),
                    new SqlParameter("@DeviceToken", (object?)deviceToken ?? DBNull.Value),
                    new SqlParameter("@Platform", (object?)platform ?? DBNull.Value),
                    new SqlParameter("@ExpiresAt", (object?)expiresAt ?? DBNull.Value),
                    new SqlParameter("@CreatedByIp", (object?)createdByIp ?? DBNull.Value))
                .ToListAsync();

            return result.First();
        }

        public async Task<AuthSpResponseDto> SaveDeviceTokenAsync(int userId,string deviceToken,string platform)
        {
            return await ExecuteWriteSpAsync("saveDeviceToken",id: userId, deviceToken: deviceToken, platform: platform);
        }

        public async Task<IReadOnlyList<DeviceTokenDto>> GetDeviceTokensAsync(int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            IEnumerable<DeviceTokenDto> tokens =
                await connection.QueryAsync<DeviceTokenDto>("dbo.sp_ManageAuth",
                    new
                    {
                        Action = "getDeviceTokens",
                        Id = userId
                    },
                    commandType: CommandType.StoredProcedure);

            return tokens.ToList();
        }

        public async Task DeactivateDeviceTokenAsync(string deviceToken)
        {
            await ExecuteWriteSpAsync("deactivateDeviceToken",deviceToken: deviceToken);
        }
    }
}