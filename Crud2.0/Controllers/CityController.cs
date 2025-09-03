using Crud2._0.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Crud2._0.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CityController : ControllerBase
    {
        private readonly ICityRepository _cityRepository;
        public CityController(ICityRepository cityRepository)
        {
            _cityRepository = cityRepository;
        }
        [HttpGet]
        [Route("getLovValue")]
        public async Task<IActionResult> GetForCityLov()
        {
            var result = await _cityRepository.SelectForLov();
            return Ok(result);
        }
    }
}
