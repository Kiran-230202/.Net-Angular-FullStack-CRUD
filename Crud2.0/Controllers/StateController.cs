using Crud2._0.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Crud2._0.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StateController : ControllerBase
    {
        private readonly IStateRepository _stateRepository;
        public StateController(IStateRepository stateRepository)
        {
            _stateRepository = stateRepository;
        }

        [HttpGet]
        [Route("getLovValue")]
        public async Task<IActionResult> GetForStateLov()
        {
            var result = await _stateRepository.SelectForLov();
            return Ok(result);
        }
    }
}
