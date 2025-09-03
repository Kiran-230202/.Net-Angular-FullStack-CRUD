using Crud2._0.Data;
using Crud2._0.Entity;
using Crud2._0.Repository;
using Dapper;

namespace Crud2._0.Business
{
    public class CitizenBusiness : ICitizenRepository
    {
        private readonly AppDbContext _context;
        public CitizenBusiness(AppDbContext context)
        {
            _context = context;
        }
        public async Task<int> DeleteCitizen(int id)
        {
            var connection = _context.CreateConnection();
            var parameters = new { Id = id };
            var result = await connection.ExecuteAsync("Citizen_Delete", commandType: System.Data.CommandType.StoredProcedure, param: parameters);
            return result;
        }

        public async Task<int> InsertCitizen(CitizenEntity citizenEntity)
        {
            var connection = _context.CreateConnection();
            var parameters = new
            {
                citizenEntity.FirstName,
                citizenEntity.LastName,
                citizenEntity.CountryId,
                citizenEntity.StateId,
                citizenEntity.CityId,
                citizenEntity.Gender,
                citizenEntity.Email,
                citizenEntity.Phone,
                citizenEntity.DOB,
                citizenEntity.PostalCode
            };
            var result = await connection.ExecuteAsync("Citizen_Insert",commandType: System.Data.CommandType.StoredProcedure, param: parameters);
            return result;
        }

        public async Task<CitizenEntity?> SelectCitizenById(int id)
        {
            var connection = _context.CreateConnection();
            var parameters = new { Id = id };
            var rusult = await connection.QueryFirstOrDefaultAsync<CitizenEntity>("Citizen_SelectForRecord", commandType: System.Data.CommandType.StoredProcedure, param: parameters);
            return rusult;
        }

        public async Task<CitizenGridEntity> SelectForGrid()
        {
            var connection = _context.CreateConnection();
            var result = await connection.QueryAsync<CitizenEntity>("Citizen_SelectForGrid", commandType: System.Data.CommandType.StoredProcedure);
            return new CitizenGridEntity{ Citizens = result.ToList() };
        }

        public async Task<CitizenListEntity> SelectForList()
        {
           var connection = _context.CreateConnection();
           using var result = await connection.QueryMultipleAsync("Citizen_SelectForList", commandType: System.Data.CommandType.StoredProcedure);
           var countries = (await result.ReadAsync<CountryMainEntity>()).ToList();
           var states = (await result.ReadAsync<StateMainEntity>()).ToList();
           var cities = (await result.ReadAsync<CityMainEntity>()).ToList();
            return new CitizenListEntity
            {
                Countries = countries,
                States = states,
                Cities = cities
            };

        }

        public async Task<int> UpdateCitizen(CitizenEntity citizenEntity)
        {
            var connection = _context.CreateConnection();
            var parameters = new
            {
                citizenEntity.Id,
                citizenEntity.FirstName,
                citizenEntity.LastName,
                citizenEntity.CountryId,
                citizenEntity.StateId,
                citizenEntity.CityId,
                citizenEntity.Gender,
                citizenEntity.Email,
                citizenEntity.Phone,
                citizenEntity.DOB,
                citizenEntity.PostalCode
            };
            var result = await connection.ExecuteAsync("Citizen_Update", commandType: System.Data.CommandType.StoredProcedure, param: parameters);
            return result;
        }
    }
}
