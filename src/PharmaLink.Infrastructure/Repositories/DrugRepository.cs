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

  public async Task AddDrugAsync(Drug drug)
  {
    await _db.Drugs.AddAsync(drug);
  }

  public void DeleteDrug(Drug drug)
  {
    drug.IsDeleted = true;

    _db.Drugs.Update(drug);
  }

  public async Task<List<Drug>> GetAllDrugsAsync()
  {
    return await _db.Drugs.AsNoTracking().ToListAsync();
  }

  public async Task<Drug?> GetDrugByIdAsync(Guid id)
  {
    return await _db.Drugs.FirstOrDefaultAsync(d => d.Id == id);
  }

  public async Task<List<Drug>> GetDrugByNameAsync(string name)
  {
    return await _db.Drugs.Where(d => d.TradeName.ToLower().StartsWith(name.ToLower())).ToListAsync();
  }

  public async Task<List<Drug>> GetDrugsByGenericNameAsync(string genericName)
  {
    return await _db.Drugs.AsNoTracking().Where(d => d.GenericName.ToLower().StartsWith(genericName.ToLower())).ToListAsync();
  }

  public async Task<List<Drug>> GetNonPrescriptionDrugsAsync()
  {
    return await _db.Drugs.AsNoTracking().Where(d => !d.RequiresPrescription).ToListAsync();
  }

  public void UpdateDrug(Drug drug)
  {
    _db.Drugs.Update(drug);
  }

  public async Task<bool> CheckNameExistAsync(string name, Guid? id)
  {
    return await _db.Drugs.AnyAsync(d => d.TradeName.ToLower() == name.ToLower() && id == null || d.Id != id);
  }
}
