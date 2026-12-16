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
        public async Task<ActionResult<DrugResponseDto>> GetById(Guid id, CancellationToken ct = default)
        {
            return await drugService.GetDrugByIdAsync(id, ct);
        }

        [HttpGet]
        public async Task<ActionResult<List<DrugResponseDto>>> GetAll(CancellationToken ct = default)
        {
            return await drugService.GetAllDrugsAsync(ct);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add(AddDrugDto dto, CancellationToken ct = default)
        {
            var created = await drugService.AddDrugAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(Guid id, UpdateDrugDto dto, CancellationToken ct = default)
        {
            await drugService.UpdateDrugAsync(id, dto, ct);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct = default)
        {
            await drugService.DeleteDrugAsync(id, ct);
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<ActionResult<List<DrugResponseDto>>> GetByName([FromQuery] string name, CancellationToken ct = default)
        {
            return await drugService.GetDrugByNameAsync(name, ct);
        }

        [HttpGet("non-prescription")]
        public async Task<ActionResult<List<DrugResponseDto>>> GetNonPrescription(CancellationToken ct = default)
        {
            return await drugService.GetNonPrescriptionDrugsAsync(ct);
        }

        [HttpGet("generic")]
        public async Task<ActionResult<List<DrugResponseDto>>> GetDrugsByGenericName([FromQuery] string genericName, CancellationToken ct = default)
        {
            return await drugService.GetDrugsByGenericNameAsync(genericName, ct);
        }
    }
}
