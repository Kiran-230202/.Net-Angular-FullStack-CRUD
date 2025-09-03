using Crud2._0.Entity;

namespace Crud2._0.Repository
{
    public interface ICityRepository
    {
        public Task<List<CityMainEntity>> SelectForLov();
    }
}
