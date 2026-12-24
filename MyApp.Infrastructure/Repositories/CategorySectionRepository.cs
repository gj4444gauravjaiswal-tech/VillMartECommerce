using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.CategorySection.Dtos;
using MyApp.Application.Features.CategorySection.Interfaces;
using MyApp.Domain.Entities;
using MyApp.Infrastructure.Persistence;

namespace MyApp.Infrastructure.Repositories
{
    public class CategorySectionRepository : ICategorySectionRepository
    {
        private readonly AppDbContext _context;
        private readonly DapperDBConFactory _connectionFactory;

        public CategorySectionRepository(AppDbContext context, DapperDBConFactory connectionFactory)
        {
            _context = context;
            _connectionFactory = connectionFactory;
        }

        public async Task<SpActionResultDto> SaveAsync(CategorySectionEntity entity, CancellationToken cancellationToken)
        {
            string action = entity.Id.HasValue && entity.Id.Value != Guid.Empty ? "UPDATE" : "INSERT";

            var rows = await _context.Database.SqlQueryRaw<SpActionResultDto>(
                @"EXEC dbo.sp_manageCategorySection
                    @Action = @Action,
                    @PublicId = @PublicId,
                    @CatSectionTitle = @CatSectionTitle,
                    @CatSectionName = @CatSectionName,
                    @CatId = @CatId,
                    @CategoryPublicId = @CategoryPublicId,
                    @CatSectionImage = @CatSectionImage,
                    @Slug = @Slug,
                    @DisplayOrder = @DisplayOrder",
                new SqlParameter("@Action", action),
                new SqlParameter("@PublicId", (object?)entity.Id?.ToString() ?? DBNull.Value),
                new SqlParameter("@CatSectionTitle", entity.CatSectionTitle),
                new SqlParameter("@CatSectionName", (object?)entity.CatSectionName ?? DBNull.Value),
                new SqlParameter("@CatId", (object?)entity.CatId ?? DBNull.Value),
                new SqlParameter("@CategoryPublicId", (object?)entity.CategoryPublicId ?? DBNull.Value),
                new SqlParameter("@CatSectionImage", (object?)entity.CatSectionImage ?? DBNull.Value),
                new SqlParameter("@Slug", (object?)entity.Slug ?? DBNull.Value),
                new SqlParameter("@DisplayOrder", entity.DisplayOrder))
                .ToListAsync(cancellationToken);

            return rows.First();
        }

        public async Task<SpActionResultDto> DeleteAsync(CategorySectionEntity entity, CancellationToken cancellationToken)
        {
            var rows = await _context.Database.SqlQueryRaw<SpActionResultDto>(
                @"EXEC dbo.sp_manageCategorySection @Action = @Action, @PublicId = @PublicId",
                new SqlParameter("@Action", "DELETE"),
                new SqlParameter("@PublicId", entity.Id?.ToString() ?? (object)DBNull.Value))
                .ToListAsync(cancellationToken);

            return rows.First();
        }

        public async Task<CategorySectionResponseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<CategorySectionResponseDto>(
                new CommandDefinition(
                    "dbo.sp_manageCategorySection",
                    new { Action = "GETBYID", PublicId = id.ToString() },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken));
        }

        public async Task<List<CategorySectionResponseDto>> GetAllAsync(CategorySectionQueryDto query, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            var rows = await connection.QueryAsync<CategorySectionResponseDto>(
                new CommandDefinition(
                    "dbo.sp_manageCategorySection",
                    new
                    {
                        Action = "GETALL",
                        query.CatId,
                        query.CategoryPublicId,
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
