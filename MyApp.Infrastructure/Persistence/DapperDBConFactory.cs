using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace MyApp.Infrastructure.Persistence
{
    public class DapperDBConFactory
    {
        private readonly IConfiguration _config;

        public DapperDBConFactory(IConfiguration config)
        {
            _config = config;
        }

        public SqlConnection CreateConnection()
        {
            var connectionString = _config.GetConnectionString("ConStr");
            return new SqlConnection(connectionString);
        }
    }
}