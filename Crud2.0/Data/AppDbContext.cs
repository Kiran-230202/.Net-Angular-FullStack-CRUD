using Microsoft.Data.SqlClient;
using System.Data;

namespace Crud2._0.Data
{
    public class AppDbContext
    {
        private readonly string _connectionString;
        public AppDbContext(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
    }
}
