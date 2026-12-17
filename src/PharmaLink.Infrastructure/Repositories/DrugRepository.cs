using Microsoft.EntityFrameworkCore;
using PharmaLink.Application.DTOs.Common;
using PharmaLink.Application.DTOs.Drugs;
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

  // public async Task<List<Drug>> GetAllDrugsAsync(CancellationToken ct = default)
  // {
  //   return await _db.Drugs.AsNoTracking().ToListAsync(ct);
  // }

  public async Task<Drug?> GetDrugByIdAsync(Guid id, CancellationToken ct = default)
  {
    return await _db.Drugs.FirstOrDefaultAsync(d => d.Id == id, ct);
  }

  //   public async Task<List<Drug>> GetDrugByNameAsync(string name, CancellationToken ct = default)
  //   {
  //     return await _db.Drugs.Where(d => d.TradeName.StartsWith(name, StringComparison.OrdinalIgnoreCase)).ToListAsync(ct);
  //   }
  //
  //   public async Task<List<Drug>> GetDrugsByGenericNameAsync(string genericName, CancellationToken ct = default)
  //   {
  //     return await _db.Drugs.AsNoTracking().Where(d => d.GenericName.StartsWith(genericName, StringComparison.OrdinalIgnoreCase)).ToListAsync(ct);
  //   }
  //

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

  public async Task<(int count, List<Drug> drugs)> GetPagedAsync(int pageSize, int pageNumber, string? search, string? generic, string? sortBy, string sortDir = "desc", CancellationToken ct = default)
  {
    var query = PagedQuery(search, generic, sortBy, sortDir);

    return (await query.CountAsync(ct), await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(ct));
  }

  public async Task<(int count, List<Drug> drugs)> GetNonPrescriptionDrugsAsync(int pageSize, int pageNumber, string? search, string? generic, string? sortBy, string sortDir = "desc", CancellationToken ct = default)
  {
    var query = PagedQuery(search, generic, sortBy, sortDir);

    query = query.Where(d => !d.RequiresPrescription);

    return (await query.CountAsync(ct), await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(ct));
  }

  private IQueryable<Drug> PagedQuery(string? search, string? generic, string? sortBy, string sortDir = "desc")
  {
    var query = _db.Drugs.AsNoTracking();

    if (search != null)
      query = _db.Drugs.Where(d => d.TradeName.StartsWith(search, StringComparison.OrdinalIgnoreCase));

    if (generic != null)
      query = query.Where(d => d.GenericName.StartsWith(generic, StringComparison.OrdinalIgnoreCase));

    query = sortBy switch
    {
      "price" => sortDir == "desc" ? query.OrderByDescending(d => d.Price) : query.OrderBy(d => d.Price),
      "generic" => sortDir == "desc" ? query.OrderByDescending(d => d.GenericName) : query.OrderBy(d => d.GenericName),
      _ => sortDir == "desc" ? query.OrderByDescending(d => d.TradeName) : query.OrderBy(d => d.TradeName)
    };

    return query;
  }
}
