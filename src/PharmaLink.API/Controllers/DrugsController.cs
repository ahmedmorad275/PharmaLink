using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PharmaLink.Application.DTOs.Drugs;
using PharmaLink.Application.Interfaces;

namespace PharmaLink.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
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
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add(AddDrugDto dto)
        {
            var created = await drugService.AddDrugAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(Guid id, UpdateDrugDto dto)
        {
            await drugService.UpdateDrugAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await drugService.DeleteDrugAsync(id);
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<ActionResult<List<DrugResponseDto>>> GetByName([FromQuery] string name)
        {
            return await drugService.GetDrugByNameAsync(name);
        }

        [HttpGet("non-prescription")]
        public async Task<ActionResult<List<DrugResponseDto>>> GetNonPrescription()
        {
            return await drugService.GetNonPrescriptionDrugsAsync();
        }

        [HttpGet("generic")]
        public async Task<ActionResult<List<DrugResponseDto>>> GetDrugsByGenericName([FromQuery] string genericName)
        {
            return await drugService.GetDrugsByGenericNameAsync(genericName);
        }
    }
}
