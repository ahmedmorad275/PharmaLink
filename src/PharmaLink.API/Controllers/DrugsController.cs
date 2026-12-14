using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PharmaLink.Application.DTOs.Drugs;
using PharmaLink.Application.Interfaces;

namespace PharmaLink.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DrugsController(IDrugService drugService) : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<ActionResult<DrugResponseDto>> GetById(Guid id)
        {
            return await drugService.GetDrugByIdAsync(id);
        }

        [HttpGet]
        public async Task<ActionResult<List<DrugResponseDto>>> GetAll()
        {
            return await drugService.GetAllDrugsAsync();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddDrugDto dto)
        {
            await drugService.AddDrugAsync(dto);
            return Created();
        }
    }
}
