using Crud2._0.Entity;

namespace Crud2._0.Repository
{
    public interface ICountryRepository
    {
        public Task<List<CountryMainEntity>> SelectForLov();
    }
}
