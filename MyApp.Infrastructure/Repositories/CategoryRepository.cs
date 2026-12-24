using System.Data;
using System.Text.Json;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.Category.Dtos;
using MyApp.Application.Features.Category.Interfaces;
using MyApp.Domain.Entities;
using MyApp.Infrastructure.Persistence;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;
    private readonly DapperDBConFactory _connectionFactory;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public CategoryRepository(AppDbContext context, DapperDBConFactory connectionFactory)
    {
        _context = context;
        _connectionFactory = connectionFactory;
    }

    public async Task<ApiResponse<object>> CreateCategory(CategoryEntity entity, CancellationToken cancellationToken)
    {
        var action = entity.Id.HasValue && entity.Id.Value != Guid.Empty ? "UPDATE" : "INSERT";

        var rows = await _context.Database
            .SqlQueryRaw<string>(
                @"EXEC dbo.sp_manageCategory
                    @Action = @Action,
                    @PublicId = @PublicId,
                    @CategoryName = @CategoryName,
                    @CategoryImage = @CategoryImage",
                new SqlParameter("@Action", action),
                new SqlParameter("@PublicId", (object?)entity.Id?.ToString() ?? DBNull.Value),
                new SqlParameter("@CategoryName", (object?)entity.CategoryName ?? DBNull.Value),
                new SqlParameter("@CategoryImage", string.IsNullOrWhiteSpace(entity.CategoryImage) ? DBNull.Value : entity.CategoryImage))
            .ToListAsync(cancellationToken);

        var json = rows.FirstOrDefault();

        if (string.IsNullOrWhiteSpace(json))
            return ApiResponse<object>.Fail(500, "Stored procedure returned no result.");

        return JsonSerializer.Deserialize<ApiResponse<object>>(json, JsonOptions)
               ?? ApiResponse<object>.Fail(500, "Could not read the stored procedure result.");
    }

    public async Task<List<CategoryResponseDto>> GetCategoryById(Guid? id, CancellationToken cancellationToken)
    {
        if (!id.HasValue || id.Value == Guid.Empty)
            return [];

        using var connection = _connectionFactory.CreateConnection();
        var result = await connection.QueryAsync<CategoryResponseDto>(
            new CommandDefinition(
                "dbo.sp_manageCategory",
                new { Action = "GETBYID", PublicId = id.Value.ToString() },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken));

        return result.AsList();
    }

    public async Task<List<CategoryResponseDto>> GetCategory(CancellationToken cancellationToken)
    {
        using var connection = _connectionFactory.CreateConnection();
        var result = await connection.QueryAsync<CategoryResponseDto>(
            new CommandDefinition(
                "dbo.sp_manageCategory",
                new { Action = "GETALL", PageNumber = 1, PageSize = 100 },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken));

        return result.AsList();
    }

    public async Task<ApiResponse<object>> DeleteCategory(Guid Id, CancellationToken cancellationToken)
    {
        var result = await _context.Database
            .SqlQueryRaw<string>(
                @"EXEC dbo.sp_manageCategory
                    @Action = @Action,
                    @PublicId = @PublicId",
                new SqlParameter("@Action", "DELETE"),
                new SqlParameter("@PublicId", SqlDbType.NVarChar, 200) { Value = Id.ToString() })
            .ToListAsync(cancellationToken);

        var json = result.FirstOrDefault();

        if (string.IsNullOrWhiteSpace(json))
            return ApiResponse<object>.Fail(500, "Stored procedure returned no result.");

        return JsonSerializer.Deserialize<ApiResponse<object>>(json, JsonOptions)
               ?? ApiResponse<object>.Fail(500, "Could not read the stored procedure result.");
    }
}
