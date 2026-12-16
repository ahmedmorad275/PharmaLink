using Microsoft.EntityFrameworkCore;
using PharmaLink.Application.Interfaces;
using PharmaLink.Domain.Entities;
using PharmaLink.Infrastructure.Persistence;

namespace PharmaLink.Infrastructure.Repositories;

public class DrugRepository : IDrugRepository
{
  private readonly PharmaLinkDb _db;

  public DrugRepository(PharmaLinkDb db)
  {
    _db = db;
  }

  public async Task AddDrugAsync(Drug drug, CancellationToken ct = default)
  {
    await _db.Drugs.AddAsync(drug, ct);
  }

  public void DeleteDrug(Drug drug)
  {
    drug.IsDeleted = true;

    _db.Drugs.Update(drug);
  }

  public async Task<List<Drug>> GetAllDrugsAsync(CancellationToken ct = default)
  {
    return await _db.Drugs.AsNoTracking().ToListAsync(ct);
  }

  public async Task<Drug?> GetDrugByIdAsync(Guid id, CancellationToken ct = default)
  {
    return await _db.Drugs.FirstOrDefaultAsync(d => d.Id == id, ct);
  }

  public async Task<List<Drug>> GetDrugByNameAsync(string name, CancellationToken ct = default)
  {
    return await _db.Drugs.Where(d => d.TradeName.ToLower().StartsWith(name.ToLower())).ToListAsync(ct);
  }

  public async Task<List<Drug>> GetDrugsByGenericNameAsync(string genericName, CancellationToken ct = default)
  {
    return await _db.Drugs.AsNoTracking().Where(d => d.GenericName.ToLower().StartsWith(genericName.ToLower())).ToListAsync(ct);
  }

  public async Task<List<Drug>> GetNonPrescriptionDrugsAsync(CancellationToken ct = default)
  {
    return await _db.Drugs.AsNoTracking().Where(d => !d.RequiresPrescription).ToListAsync(ct);
  }

  public void UpdateDrug(Drug drug)
  {
    _db.Drugs.Update(drug);
  }

  public async Task<bool> CheckNameExistAsync(string name, Guid? id, CancellationToken ct = default)
  {
    var query = _db.Drugs.Where(d => d.TradeName.ToLower() == name.ToLower());

    if (id.HasValue)
      query = query.Where(d => d.Id != id.Value);

    return await query.AnyAsync(ct);
  }

  public async Task<bool> HasStockAsync(Guid id, CancellationToken ct = default)
  {
    return await _db.Batches.AnyAsync(b => b.DrugId == id && b.Quantity > 0, ct);
  }
}
