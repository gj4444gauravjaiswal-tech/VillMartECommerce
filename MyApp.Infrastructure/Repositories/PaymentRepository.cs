using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.Payment.Dtos;
using MyApp.Application.Features.Payment.Interfaces;
using MyApp.Domain.Entities;
using MyApp.Infrastructure.Persistence;

namespace MyApp.Infrastructure.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly AppDbContext _context;
        private readonly DapperDBConFactory _connectionFactory;

        public PaymentRepository(AppDbContext context, DapperDBConFactory connectionFactory)
        {
            _context = context;
            _connectionFactory = connectionFactory;
        }

        public async Task<SpActionResultDto> CreatePaymentAsync(PaymentEntity entity, CancellationToken cancellationToken)
        {
            var rows = await _context.Database.SqlQueryRaw<SpActionResultDto>(
                @"EXEC dbo.sp_managePayment
                    @Action = @Action,
                    @OrderId = @OrderId,
                    @UserId = @UserId,
                    @Amount = @Amount,
                    @Currency = @Currency,
                    @PaymentMethod = @PaymentMethod,
                    @RazorpayOrderId = @RazorpayOrderId,
                    @PayloadJson = @PayloadJson",
                new SqlParameter("@Action", "CREATEPAYMENT"),
                new SqlParameter("@OrderId", entity.OrderId),
                new SqlParameter("@UserId", entity.UserId),
                new SqlParameter("@Amount", entity.Amount),
                new SqlParameter("@Currency", entity.Currency),
                new SqlParameter("@PaymentMethod", entity.PaymentMethod),
                new SqlParameter("@RazorpayOrderId", entity.RazorpayOrderId),
                new SqlParameter("@PayloadJson", (object?)entity.PayloadJson ?? DBNull.Value))
                .ToListAsync(cancellationToken);

            return rows.First();
        }

        public async Task<SpActionResultDto> VerifyPaymentAsync(PaymentEntity entity, CancellationToken cancellationToken)
        {
            var rows = await _context.Database.SqlQueryRaw<SpActionResultDto>(
                @"EXEC dbo.sp_managePayment
                    @Action = @Action,
                    @UserId = @UserId,
                    @RazorpayOrderId = @RazorpayOrderId,
                    @RazorpayPaymentId = @RazorpayPaymentId,
                    @RazorpaySignature = @RazorpaySignature",
                new SqlParameter("@Action", "VERIFYPAYMENT"),
                new SqlParameter("@UserId", entity.UserId),
                new SqlParameter("@RazorpayOrderId", entity.RazorpayOrderId),
                new SqlParameter("@RazorpayPaymentId", (object?)entity.RazorpayPaymentId ?? DBNull.Value),
                new SqlParameter("@RazorpaySignature", (object?)entity.RazorpaySignature ?? DBNull.Value))
                .ToListAsync(cancellationToken);

            return rows.First();
        }

        public async Task<SpActionResultDto> FailPaymentAsync(PaymentEntity entity, CancellationToken cancellationToken)
        {
            var rows = await _context.Database.SqlQueryRaw<SpActionResultDto>(
                @"EXEC dbo.sp_managePayment
                    @Action = @Action,
                    @RazorpayOrderId = @RazorpayOrderId,
                    @FailureReason = @FailureReason",
                new SqlParameter("@Action", "FAILPAYMENT"),
                new SqlParameter("@RazorpayOrderId", entity.RazorpayOrderId),
                new SqlParameter("@FailureReason", (object?)entity.FailureReason ?? DBNull.Value))
                .ToListAsync(cancellationToken);

            return rows.First();
        }

        public async Task<List<PaymentResponseDto>> GetAllAsync(PaymentQueryDto query, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            var rows = await connection.QueryAsync<PaymentResponseDto>(
                new CommandDefinition(
                    "dbo.sp_managePayment",
                    new
                    {
                        Action = "GETALL",
                        query.UserId,
                        query.OrderId,
                        query.PageNumber,
                        query.PageSize
                    },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken));

            return rows.AsList();
        }
    }
}
