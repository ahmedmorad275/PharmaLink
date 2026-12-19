using PharmaLink.Application.DTOs.Common;
using PharmaLink.Domain.Entities;

namespace PharmaLink.Application.Interfaces;

public interface IDrugRepository
{
  Task AddDrugAsync(Drug drug, CancellationToken ct = default);
  void UpdateDrug(Drug drug);
  void DeleteDrug(Drug drug);
  Task<Drug?> GetDrugByIdAsync(Guid id, CancellationToken ct = default);
  Task<bool> CheckNameExistAsync(string name, Guid? id, CancellationToken ct = default);
  Task<List<Batch>> GetInStockBatchesAsync(Guid id, CancellationToken ct = default);
  Task<(int count, List<Drug> drugs)> GetPagedAsync(int pageSize, int pageNumber, string? search, string? generic, string? sortBy, string sortDir, bool? requirePrescription, CancellationToken ct = default);
}
