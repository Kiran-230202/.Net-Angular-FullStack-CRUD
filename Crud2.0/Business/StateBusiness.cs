using Crud2._0.Data;
using Crud2._0.Entity;
using Crud2._0.Repository;
using Dapper;

namespace Crud2._0.Business
{
    public class StateBusiness : IStateRepository
    {
        private readonly AppDbContext _context;
        public StateBusiness(AppDbContext context)
        {
            _context = context; 
        }
        public async Task<List<StateMainEntity>> SelectForLov()
        {
            var connection = _context.CreateConnection();
            var result = await connection.QueryAsync<StateMainEntity>("State_SelectForLov", commandType: System.Data.CommandType.StoredProcedure);
            return result.ToList();
        }
    }
}
