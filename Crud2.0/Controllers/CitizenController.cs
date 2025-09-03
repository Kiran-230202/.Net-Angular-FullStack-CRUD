using Crud2._0.Entity;
using Crud2._0.Repository;
using Microsoft.AspNetCore.Mvc;

namespace Crud2._0.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CitizenController : ControllerBase
    {
        private readonly ICitizenRepository _citizenRepository;
        public CitizenController(ICitizenRepository citizenRepository)
        {
            _citizenRepository = citizenRepository;
        }
        [HttpPost]
        [Route("insert-citizen")]
        public async Task<IActionResult> Insert(CitizenEntity citizenEntity)
        {
            var result = await _citizenRepository.InsertCitizen(citizenEntity);
            return Ok(result);
        }

        [HttpPost]
        [Route("update-citizen")]
        public async Task<IActionResult> Update(CitizenEntity citizenEntity)
        {
            var result = await _citizenRepository.UpdateCitizen(citizenEntity);
            return Ok(result);
        }

        [HttpPost]
        [Route("delete-citizen/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _citizenRepository.DeleteCitizen(id);
            return Ok(result);
        }

        [HttpPost]
        [Route("select-citizen-by-id/{id}")]
        public async Task<IActionResult> SelectById(int id)
        {
            var result = await _citizenRepository.SelectCitizenById(id);
            return Ok(result);
        }

        [HttpGet]
        [Route("select-for-grid")]
        public async Task<IActionResult> SelectForGrid()
        {
            var result = await _citizenRepository.SelectForGrid();
            return Ok(result);
        }

        [HttpGet]
        [Route("select-for-list")]
        public async Task<IActionResult> SelectForList()
        {
            var result = await _citizenRepository.SelectForList();
            return Ok(result);
        }
    }
}
