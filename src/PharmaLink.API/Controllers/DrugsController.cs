using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PharmaLink.Application.DTOs.Common;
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
    public async Task<ActionResult<PagedResult<DrugResponseDto>>> GetAll([FromQuery] int pageSize = 10, [FromQuery] int pageNumber = 1, CancellationToken ct = default)
    {
      return await drugService.GetAllDrugsAsync(pageSize, pageNumber, ct);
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
    public async Task<ActionResult<PagedResult<DrugResponseDto>>> GetByName([FromQuery] string name, [FromQuery] int pageSize = 10, [FromQuery] int pageNumber = 1, CancellationToken ct = default)
    {
      return await drugService.GetDrugByNameAsync(name, pageSize, pageNumber, ct);
    }

    [HttpGet("non-prescription")]
    public async Task<ActionResult<PagedResult<DrugResponseDto>>> GetNonPrescription([FromQuery] int pageSize = 10, [FromQuery] int pageNumber = 1, CancellationToken ct = default)
    {
      return await drugService.GetNonPrescriptionDrugsAsync(pageSize, pageNumber, ct);
    }

    [HttpGet("generic")]
    public async Task<ActionResult<PagedResult<DrugResponseDto>>> GetDrugsByGenericName([FromQuery] string genericName, [FromQuery] int pageSize = 10, [FromQuery] int pageNumber = 1, CancellationToken ct = default)
    {
      return await drugService.GetDrugsByGenericNameAsync(genericName, pageSize, pageNumber, ct);
    }
  }
}
