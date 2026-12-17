using PharmaLink.Application.DTOs.Common;
using PharmaLink.Application.DTOs.Drugs;

namespace PharmaLink.Application.Interfaces;

public interface IDrugService
{
  Task<DrugResponseDto> AddDrugAsync(AddDrugDto dto, CancellationToken ct = default);
  Task UpdateDrugAsync(Guid id, UpdateDrugDto dto, CancellationToken ct = default);
  Task DeleteDrugAsync(Guid id, CancellationToken ct = default);
  Task<DrugResponseDto> GetDrugByIdAsync(Guid id, CancellationToken ct = default);
  Task<PagedResult<DrugResponseDto>> GetDrugsByNameAsync(string name, int pageSize, int pageNumber, string sortBy, string sortDir, CancellationToken ct = default);
  Task<PagedResult<DrugResponseDto>> GetAllDrugsAsync(int pageSize, int pageNumber, string sortBy, string sortDir, CancellationToken ct = default);
  Task<PagedResult<DrugResponseDto>> GetNonPrescriptionDrugsAsync(int pageSize, int pageNumber, string sortBy, string sortDir, CancellationToken ct = default);
  Task<PagedResult<DrugResponseDto>> GetDrugsByGenericNameAsync(string genericName, int pageSize, int pageNumber, string sortBy, string sortDir, CancellationToken ct = default);
}
