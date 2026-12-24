using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.Order.Dtos;
using MyApp.Application.Features.Order.Interfaces;
using MyApp.Domain.Entities;
using MyApp.Infrastructure.Persistence;

namespace MyApp.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;
        private readonly DapperDBConFactory _connectionFactory;

        public OrderRepository(AppDbContext context, DapperDBConFactory connectionFactory)
        {
            _context = context;
            _connectionFactory = connectionFactory;
        }

        public async Task<SpActionResultDto> CreateOrderAsync(OrderEntity entity, CancellationToken cancellationToken)
        {
            var rows = await _context.Database.SqlQueryRaw<SpActionResultDto>(
                @"EXEC dbo.sp_manageOrder
                    @Action = @Action,
                    @UserId = @UserId,
                    @AddressId = @AddressId,
                    @HubId = @HubId,
                    @ShippingName = @ShippingName,
                    @ShippingPhone = @ShippingPhone,
                    @ShippingAddress = @ShippingAddress,
                    @ShippingCity = @ShippingCity,
                    @ShippingPincode = @ShippingPincode,
                    @DeliverySlot = @DeliverySlot,
                    @EtaMinutes = @EtaMinutes,
                    @CouponCode = @CouponCode,
                    @PaymentMethod = @PaymentMethod,
                    @Notes = @Notes,
                    @ItemsJson = @ItemsJson",
                new SqlParameter("@Action", "CREATEORDER"),
                new SqlParameter("@UserId", entity.UserId),
                new SqlParameter("@AddressId", (object?)entity.AddressId ?? DBNull.Value),
                new SqlParameter("@HubId", (object?)entity.HubId ?? DBNull.Value),
                new SqlParameter("@ShippingName", entity.ShippingName),
                new SqlParameter("@ShippingPhone", entity.ShippingPhone),
                new SqlParameter("@ShippingAddress", entity.ShippingAddress),
                new SqlParameter("@ShippingCity", entity.ShippingCity),
                new SqlParameter("@ShippingPincode", entity.ShippingPincode),
                new SqlParameter("@DeliverySlot", entity.DeliverySlot),
                new SqlParameter("@EtaMinutes", entity.EtaMinutes),
                new SqlParameter("@CouponCode", (object?)entity.CouponCode ?? DBNull.Value),
                new SqlParameter("@PaymentMethod", entity.PaymentMethod),
                new SqlParameter("@Notes", (object?)entity.Notes ?? DBNull.Value),
                new SqlParameter("@ItemsJson", entity.ItemsJson))
                .ToListAsync(cancellationToken);

            return rows.First();
        }

        public async Task<SpActionResultDto> UpdateOrderStatusAsync(OrderStatusUpdateEntity entity, CancellationToken cancellationToken)
        {
            var rows = await _context.Database.SqlQueryRaw<SpActionResultDto>(
                @"EXEC dbo.sp_manageOrder
                    @Action = @Action,
                    @OrderId = @OrderId,
                    @PublicId = @PublicId,
                    @OrderStatus = @OrderStatus,
                    @Remarks = @Remarks,
                    @DeliveryPartnerId = @DeliveryPartnerId,
                    @UpdatedByUserId = @UpdatedByUserId,
                    @UpdatedByRole = @UpdatedByRole",
                new SqlParameter("@Action", "UPDATESTATUS"),
                new SqlParameter("@OrderId", (object?)entity.OrderId ?? DBNull.Value),
                new SqlParameter("@PublicId", (object?)entity.PublicId ?? DBNull.Value),
                new SqlParameter("@OrderStatus", entity.OrderStatus),
                new SqlParameter("@Remarks", (object?)entity.Remarks ?? DBNull.Value),
                new SqlParameter("@DeliveryPartnerId", (object?)entity.DeliveryPartnerId ?? DBNull.Value),
                new SqlParameter("@UpdatedByUserId", entity.UpdatedByUserId),
                new SqlParameter("@UpdatedByRole", entity.UpdatedByRole))
                .ToListAsync(cancellationToken);

            return rows.First();
        }

        public async Task<OrderResponseDto?> GetByIdAsync(Guid? publicId, int? orderId, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<OrderResponseDto>(
                new CommandDefinition(
                    "dbo.sp_manageOrder",
                    new { Action = "GETBYID", PublicId = publicId, OrderId = orderId },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken));
        }

        public async Task<List<OrderResponseDto>> GetAllAsync(OrderQueryDto query, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            var rows = await connection.QueryAsync<OrderResponseDto>(
                new CommandDefinition(
                    "dbo.sp_manageOrder",
                    new
                    {
                        Action = "GETALL",
                        query.UserId,
                        query.ShopkeeperId,
                        query.DeliveryPartnerId,
                        query.OrderStatus,
                        query.PageNumber,
                        query.PageSize,
                        Search = query.SearchTerm
                    },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken));

            return rows.AsList();
        }

        public async Task<List<OrderItemDto>> GetOrderItemsAsync(int orderId, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            var rows = await connection.QueryAsync<OrderItemDto>(
                new CommandDefinition(
                    "SELECT Id, OrderId, ProductId, ShopkeeperId, ProductTitle, VariantLabel, ProductImage, UnitPrice, Quantity, LineTotal, CommissionPercent, AdminCommissionAmount, ShopkeeperNetAmount, ItemStatus FROM dbo.tbl_OrderItem WHERE OrderId = @OrderId ORDER BY Id ASC",
                    new { OrderId = orderId },
                    cancellationToken: cancellationToken));

            return rows.AsList();
        }

        public async Task<List<OrderStatusHistoryDto>> GetOrderStatusHistoryAsync(int orderId, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            var rows = await connection.QueryAsync<OrderStatusHistoryDto>(
                new CommandDefinition(
                    "SELECT Id, OrderId, OrderStatus, Remarks, UpdatedByRole, CreatedAt FROM dbo.tbl_OrderStatusHistory WHERE OrderId = @OrderId ORDER BY CreatedAt ASC",
                    new { OrderId = orderId },
                    cancellationToken: cancellationToken));

            return rows.AsList();
        }
    }
}
