using PharmaLink.Application.DTOs.Common;
using PharmaLink.Domain.Entities;

namespace PharmaLink.Application.Interfaces;

public interface IDrugRepository
{
  Task AddDrugAsync(Drug drug, CancellationToken ct = default);
  void UpdateDrug(Drug drug);
  void DeleteDrug(Drug drug);
  Task<Drug?> GetDrugByIdAsync(Guid id, CancellationToken ct = default);
  // Task<List<Drug>> GetDrugByNameAsync(string name, CancellationToken ct = default);
  // Task<List<Drug>> GetAllDrugsAsync(CancellationToken ct = default);
  // Task<List<Drug>> GetDrugsByGenericNameAsync(string genericName, CancellationToken ct = default);
  Task<bool> CheckNameExistAsync(string name, Guid? id, CancellationToken ct = default);
  Task<bool> HasStockAsync(Guid id, CancellationToken ct = default);
  Task<(int count, List<Drug> drugs)> GetNonPrescriptionDrugsAsync(int pageSize, int pageNumber, string? search, string? generic, string? sortBy, string sortDir = "desc", CancellationToken ct = default);
  Task<(int count, List<Drug> drugs)> GetPagedAsync(int pageSize, int pageNumber, string? search, string? generic, string? sortBy, string sortDir = "desc", CancellationToken ct = default);

}
