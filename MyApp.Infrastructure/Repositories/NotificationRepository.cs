using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.Notification.Dtos;
using MyApp.Application.Features.Notification.Interfaces;
using MyApp.Infrastructure.Persistence;

namespace MyApp.Infrastructure.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly AppDbContext _context;
        private readonly DapperDBConFactory _connectionFactory;

        public NotificationRepository(AppDbContext context, DapperDBConFactory connectionFactory)
        {
            _context = context;
            _connectionFactory = connectionFactory;
        }

        public async Task InsertAsync(int userId, string title, string message, string channel, string category, string? actionUrl, string? referenceId, CancellationToken cancellationToken)
        {
            await _context.Database.ExecuteSqlRawAsync(
                @"EXEC dbo.sp_manageNotification
                    @Action = @Action,
                    @UserId = @UserId,
                    @Title = @Title,
                    @Message = @Message,
                    @Channel = @Channel,
                    @Category = @Category,
                    @ActionUrl = @ActionUrl,
                    @ReferenceId = @ReferenceId",
                new SqlParameter("@Action", "INSERT"),
                new SqlParameter("@UserId", userId),
                new SqlParameter("@Title", title),
                new SqlParameter("@Message", message),
                new SqlParameter("@Channel", channel),
                new SqlParameter("@Category", category),
                new SqlParameter("@ActionUrl", (object?)actionUrl ?? DBNull.Value),
                new SqlParameter("@ReferenceId", (object?)referenceId ?? DBNull.Value));
        }

        public async Task<List<int>> BroadcastOfferAsync(string title, string message, string channel, string category, string? actionUrl, string? referenceId, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            var userIds = await connection.QueryAsync<int>(
                new CommandDefinition(
                    "dbo.sp_manageNotification",
                    new
                    {
                        Action = "BROADCASTOFFER",
                        Title = title,
                        Message = message,
                        Channel = channel,
                        Category = category,
                        ActionUrl = actionUrl ?? "/shop",
                        ReferenceId = referenceId
                    },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken));

            return userIds.AsList();
        }

        public async Task<List<NotificationResponseDto>> GetAllAsync(int userId, PaginationRequestDto query, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            var rows = await connection.QueryAsync<NotificationResponseDto>(
                new CommandDefinition(
                    "dbo.sp_manageNotification",
                    new
                    {
                        Action = "GETALL",
                        UserId = userId,
                        query.PageNumber,
                        query.PageSize
                    },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken));

            return rows.AsList();
        }

        public async Task MarkReadAsync(int userId, long? id, CancellationToken cancellationToken)
        {
            await _context.Database.ExecuteSqlRawAsync(
                @"EXEC dbo.sp_manageNotification @Action = @Action, @UserId = @UserId, @Id = @Id",
                new SqlParameter("@Action", "MARKREAD"),
                new SqlParameter("@UserId", userId),
                new SqlParameter("@Id", (object?)id ?? DBNull.Value));
        }
    }
}
