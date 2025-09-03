using Crud2._0.Data;
using Crud2._0.Entity;
using Crud2._0.Repository;
using Dapper;

namespace Crud2._0.Business
{
    public class CountryBusiness : ICountryRepository
    {
        private readonly AppDbContext _context;
        public CountryBusiness(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<CountryMainEntity>> SelectForLov()
        {
            var connection = _context.CreateConnection();
            var result = await connection.QueryAsync<CountryMainEntity>("Country_SelectForLOV", commandType: System.Data.CommandType.StoredProcedure);
            return result.ToList();
        }
    }
}
