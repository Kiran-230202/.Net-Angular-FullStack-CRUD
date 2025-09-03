using Crud2._0.Entity;

namespace Crud2._0.Repository
{
    public interface IStateRepository
    {
        public Task<List<StateMainEntity>>SelectForLov();
    }
}
