using Crud2._0.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Crud2._0.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly ICountryRepository _countryRepository;
        public CountryController(ICountryRepository countryRepository)
        {
            _countryRepository = countryRepository;
        }

        [HttpGet]
        [Route("getLovValue")]
        public async Task<IActionResult> GetForCountryLov()
        {
            var result = await _countryRepository.SelectForLov();
            return Ok(result);
        }
    }
}
