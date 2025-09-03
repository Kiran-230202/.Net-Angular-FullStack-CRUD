using Crud2._0.Data;
using Crud2._0.Entity;
using Crud2._0.Repository;
using Dapper;

namespace Crud2._0.Business
{
    public class CityBusiness : ICityRepository
    {
        private readonly AppDbContext _context;
        public CityBusiness(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<CityMainEntity>> SelectForLov()
        {
            var connection = _context.CreateConnection();
            var result = await connection.QueryAsync<CityMainEntity>("City_SelectForLov", commandType: System.Data.CommandType.StoredProcedure);
            return result.ToList();
        }
    }
}
