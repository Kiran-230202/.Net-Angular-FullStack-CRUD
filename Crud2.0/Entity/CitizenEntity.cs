using System.Text.Json.Serialization;

namespace Crud2._0.Entity
{
    public class CitizenMainEntity
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public class CitizenEntity: CitizenMainEntity
    {
        public int CountryId { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string CountryName { get; set; } = string.Empty;
        public int StateId { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string StateName { get; set; } = string.Empty;
        public int CityId { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string CityName { get; set; } = string.Empty;
        public bool Gender { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string GenderValue {get; set; }
        public string Phone { get; set; } = string.Empty;
        public DateTime DOB { get; set; }
        public string PostalCode { get; set; } = string.Empty;
    }

    public class CitizenGridEntity
    {
        public List<CitizenEntity> Citizens { get; set; } = new List<CitizenEntity>();
    }

    public class CitizenListEntity
    {
        public List<CountryMainEntity> Countries { get; set; } = new List<CountryMainEntity>();
        public List<StateMainEntity> States { get; set; } = new List<StateMainEntity>();
        public List<CityMainEntity> Cities { get; set; } = new List<CityMainEntity>();
    }
}

