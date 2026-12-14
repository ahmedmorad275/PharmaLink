using System;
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
        return await _db.Drugs.ToListAsync();
    }

    public async Task<Drug?> GetDrugByIdAsync(Guid id)
    {
        return await _db.Drugs.FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<Drug?> GetDrugByNameAsync(string name)
    {
        return await _db.Drugs.FirstOrDefaultAsync(d => d.TradeName == name);
    }

    public async Task<List<Drug>> GetDrugsByGenericNameAsync(string genericName)
    {
        return await _db.Drugs.Where(d => d.GenericName == genericName).ToListAsync();
    }

    public async Task<List<Drug>> GetNonPrescriptionDrugsAsync()
    {
        return await _db.Drugs.Where(d => !d.RequiresPrescription).ToListAsync();
    }

    public void UpdateDrug(Drug drug)
    {
        _db.Drugs.Update(drug);
    }
}
