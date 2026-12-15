using System;
using PharmaLink.Application.DTOs.Drugs;

namespace PharmaLink.Application.Interfaces;

public interface IDrugService
{
    Task<DrugResponseDto> AddDrugAsync(AddDrugDto dto, CancellationToken ct = default);
    Task UpdateDrugAsync(Guid id, UpdateDrugDto dto, CancellationToken ct = default);
    Task DeleteDrugAsync(Guid id, CancellationToken ct = default);
    Task<DrugResponseDto> GetDrugByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<DrugResponseDto>> GetDrugByNameAsync(string name, CancellationToken ct = default);
    Task<List<DrugResponseDto>> GetAllDrugsAsync(CancellationToken ct = default);
    Task<List<DrugResponseDto>> GetNonPrescriptionDrugsAsync(CancellationToken ct = default);
    Task<List<DrugResponseDto>> GetDrugsByGenericNameAsync(string genericName, CancellationToken ct = default);
}
