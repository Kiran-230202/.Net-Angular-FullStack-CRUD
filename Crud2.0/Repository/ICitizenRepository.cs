using Crud2._0.Entity;

namespace Crud2._0.Repository
{
    public interface ICitizenRepository
    {
        public Task<int> InsertCitizen(CitizenEntity citizenEntity);
        public Task<int> UpdateCitizen(CitizenEntity citizenEntity);
        public Task<int> DeleteCitizen(int id);
        public Task<CitizenEntity?> SelectCitizenById(int id);
        public Task<CitizenGridEntity> SelectForGrid();
        public Task<CitizenListEntity> SelectForList();
    }
}
