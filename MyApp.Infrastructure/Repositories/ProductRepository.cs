using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.Product.Dtos;
using MyApp.Application.Features.Product.Interfaces;
using MyApp.Domain.Entities;
using MyApp.Infrastructure.Persistence;

namespace MyApp.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;
        private readonly DapperDBConFactory _connectionFactory;

        public ProductRepository(AppDbContext context, DapperDBConFactory connectionFactory)
        {
            _context = context;
            _connectionFactory = connectionFactory;
        }

        public async Task<SpActionResultDto> SaveAsync(ProductEntity entity, CancellationToken cancellationToken)
        {
            string action = entity.Id.HasValue && entity.Id.Value != Guid.Empty ? "UPDATE" : "INSERT";

            var rows = await _context.Database.SqlQueryRaw<SpActionResultDto>(
                @"EXEC dbo.sp_manageProduct
                    @Action = @Action,
                    @PublicId = @PublicId,
                    @ShopkeeperId = @ShopkeeperId,
                    @ProductTitle = @ProductTitle,
                    @ProductName = @ProductName,
                    @ProductCatSec = @ProductCatSec,
                    @CatSectionPublicId = @CatSectionPublicId,
                    @ProductDesc = @ProductDesc,
                    @ProductImage = @ProductImage,
                    @Brand = @Brand,
                    @Unit = @Unit,
                    @Price = @Price,
                    @OldPrice = @OldPrice,
                    @StockQuantity = @StockQuantity,
                    @EtaMinutes = @EtaMinutes,
                    @IsOrganic = @IsOrganic,
                    @IsBestSeller = @IsBestSeller,
                    @IsTrending = @IsTrending,
                    @HighlightsJson = @HighlightsJson",
                new SqlParameter("@Action", action),
                new SqlParameter("@PublicId", (object?)entity.Id?.ToString() ?? DBNull.Value),
                new SqlParameter("@ShopkeeperId", (object?)entity.ShopkeeperId ?? DBNull.Value),
                new SqlParameter("@ProductTitle", entity.ProductTitle),
                new SqlParameter("@ProductName", entity.ProductName),
                new SqlParameter("@ProductCatSec", (object?)entity.ProductCatSec ?? DBNull.Value),
                new SqlParameter("@CatSectionPublicId", (object?)entity.CatSectionPublicId ?? DBNull.Value),
                new SqlParameter("@ProductDesc", (object?)entity.ProductDesc ?? DBNull.Value),
                new SqlParameter("@ProductImage", (object?)entity.ProductImage ?? DBNull.Value),
                new SqlParameter("@Brand", (object?)entity.Brand ?? DBNull.Value),
                new SqlParameter("@Unit", (object?)entity.Unit ?? DBNull.Value),
                new SqlParameter("@Price", entity.Price),
                new SqlParameter("@OldPrice", (object?)entity.OldPrice ?? DBNull.Value),
                new SqlParameter("@StockQuantity", entity.StockQuantity),
                new SqlParameter("@EtaMinutes", entity.EtaMinutes),
                new SqlParameter("@IsOrganic", entity.IsOrganic),
                new SqlParameter("@IsBestSeller", entity.IsBestSeller),
                new SqlParameter("@IsTrending", entity.IsTrending),
                new SqlParameter("@HighlightsJson", (object?)entity.HighlightsJson ?? DBNull.Value))
                .ToListAsync(cancellationToken);

            return rows.First();
        }

        public async Task<SpActionResultDto> DeleteAsync(ProductEntity entity, CancellationToken cancellationToken)
        {
            var rows = await _context.Database.SqlQueryRaw<SpActionResultDto>(
                @"EXEC dbo.sp_manageProduct @Action = @Action, @PublicId = @PublicId, @ShopkeeperId = @ShopkeeperId",
                new SqlParameter("@Action", "DELETE"),
                new SqlParameter("@PublicId", entity.Id?.ToString() ?? (object)DBNull.Value),
                new SqlParameter("@ShopkeeperId", (object?)entity.ShopkeeperId ?? DBNull.Value))
                .ToListAsync(cancellationToken);

            return rows.First();
        }

        public async Task<ProductResponseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<ProductResponseDto>(
                new CommandDefinition(
                    "dbo.sp_manageProduct",
                    new { Action = "GETBYID", PublicId = id.ToString() },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken));
        }

        public async Task<List<ProductResponseDto>> GetAllAsync(ProductQueryDto query, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            var rows = await connection.QueryAsync<ProductResponseDto>(
                new CommandDefinition(
                    "dbo.sp_manageProduct",
                    new
                    {
                        Action = "GETALL",
                        query.CategoryId,
                        query.CategoryPublicId,
                        query.ProductCatSec,
                        query.CatSectionPublicId,
                        query.ShopkeeperId,
                        query.IsOrganic,
                        query.OnlyDeals,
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
    }
}
