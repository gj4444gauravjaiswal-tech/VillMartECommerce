using Dapper;
using Microsoft.Extensions.Configuration;
using MyApp.Application.Features.City.Dtos;
using MyApp.Application.Features.City.Interfaces;
using MyApp.Domain.Entities;
using MyApp.Infrastructure.Persistence;

namespace MyApp.Infrastructure.Repositories
{
    public class CityRepository : ICityRepository
    {
        private readonly DapperDBConFactory _connectionFactory;

        public CityRepository(DapperDBConFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<bool> CreateAsync(CityEntity city)
        {
            using var connection = _connectionFactory.CreateConnection();

            var query = @"INSERT INTO dbo.tbl_City(Cit_Name, St_Id, CreatedAt, Status) VALUES (@Cit_Name, @St_Id, GETDATE(), 1);
                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

            return await connection.ExecuteScalarAsync<bool>(query, city);
        }

        public async Task<List<CityResponseDto>> GetAllAsync()
        {
            using var connection = _connectionFactory.CreateConnection();

            var query = @"SELECT
                    c.Id,
                    c.Cit_Name AS CityName,
                    s.Id AS StateId,
                    s.St_Name AS StateName,
                    co.Con_Name AS CountryName FROM dbo.tbl_City c 
                INNER JOIN dbo.tbl_State s ON c.St_Id = s.Id 
                INNER JOIN dbo.tbl_Country co ON s.Con_Id = co.Id
                WHERE c.Status = 1 AND s.Status = 1 AND co.Status = 1";

            var result = await connection.QueryAsync<CityResponseDto>(query);

            return result.ToList();
        }

        public async Task<CityResponseDto?> GetByIdAsync(int id)
        {
            using var connection = _connectionFactory.CreateConnection();

            var query = @"SELECT
                    c.Id,
                    c.Cit_Name AS CityName,
                    s.Id AS StateId,
                    s.St_Name AS StateName,
                    co.Con_Name AS CountryName
                FROM dbo.tbl_City c
                INNER JOIN dbo.tbl_State s ON c.St_Id = s.Id
                INNER JOIN dbo.tbl_Country co ON s.Con_Id = co.Id
                WHERE c.Id = @Id AND c.Status = 1 AND s.Status = 1 AND co.Status = 1";

            return await connection.QueryFirstOrDefaultAsync<CityResponseDto>(query, new { Id = id });
        }

        public async Task<bool> UpdateAsync(CityEntity city)
        {
            try
            {
                using var connection = _connectionFactory.CreateConnection();

                var query = @"UPDATE dbo.tbl_City
                SET Cit_Name = @Cit_Name,
                    St_Id = @St_Id,
                    UpdatedAt = GETDATE()
                WHERE Id = @Id AND Status = 1";

                var rows = await connection.ExecuteAsync(query, new
                {
                    Id = city.Id,
                    city.Cit_Name,
                    city.St_Id
                });

                return rows > 0;
            }
            catch(Exception ex)
            {
                throw;
            }
        }

        public async Task<bool> DeleteAsync(DeleteCityRequest request)
        {
            using var connection = _connectionFactory.CreateConnection();

            var query = @"UPDATE dbo.tbl_City
                  SET Status = 0,
                      UpdatedAt = GETDATE()
                  WHERE Id IN @Ids AND Status = 1";

            var rows = await connection.ExecuteAsync(query, new { Ids = request.Ids });

            return rows > 0;
        }
    }
}