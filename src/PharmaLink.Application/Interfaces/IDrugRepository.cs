using System;
using PharmaLink.Domain.Entities;

namespace PharmaLink.Application.Interfaces;

public interface IDrugRepository
{
    Task AddDrugAsync(Drug drug);
    void UpdateDrug(Drug drug);
    void DeleteDrug(Drug drug);
    Task<Drug?> GetDrugByIdAsync(Guid id);
    Task<List<Drug>> GetDrugByNameAsync(string name);
    Task<List<Drug>> GetAllDrugsAsync();
    Task<List<Drug>> GetNonPrescriptionDrugsAsync();
    Task<List<Drug>> GetDrugsByGenericNameAsync(string genericName);
    Task<bool> CheckNameExistAsync(string name, Guid? id);
}
