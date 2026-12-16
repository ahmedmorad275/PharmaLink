using PharmaLink.Application.DTOs.Drugs;
using PharmaLink.Application.Interfaces;
using PharmaLink.Domain.Entities;
using PharmaLink.Domain.Exceptions;

namespace PharmaLink.Application.Services;

public class DrugService : IDrugService
{
  private readonly IDrugRepository _drugRepository;
  private readonly IUnitOfWork _uow;

  public DrugService(IDrugRepository drugRepository, IUnitOfWork uow)
  {
    _drugRepository = drugRepository;
    _uow = uow;
  }

  public async Task<DrugResponseDto> AddDrugAsync(AddDrugDto dto, CancellationToken ct = default)
  {
    if (await _drugRepository.CheckNameExistAsync(dto.Name, null, ct))
      throw new ConflictException($"Drug with name: {dto.Name} already exist.");

    var drug = new Drug()
    {
      CompanyName = dto.CompanyName,
      GenericName = dto.GenericName,
      Price = dto.Price,
      TradeName = dto.Name,
      ReorderLevel = dto.ReorderLevel,
      RequiresPrescription = dto.RequirePrescription,
      IsDeleted = false
    };
    await _drugRepository.AddDrugAsync(drug, ct);
    await _uow.SaveChangesAsync(ct);
    return ToDrugResponse(drug);
  }

  public async Task DeleteDrugAsync(Guid id, CancellationToken ct = default)
  {
    var drug = await _drugRepository.GetDrugByIdAsync(id, ct) ?? throw new NotFoundException("Drug not found.");
    if (await _drugRepository.HasStockAsync(drug.Id, ct))
      throw new ConflictException("Drug has stock quantity.");

    _drugRepository.DeleteDrug(drug);

    await _uow.SaveChangesAsync(ct);
  }

  public async Task<List<DrugResponseDto>> GetAllDrugsAsync(CancellationToken ct = default)
  {
    var drugs = await _drugRepository.GetAllDrugsAsync(ct);
    return drugs.Select(ToDrugResponse).ToList();
  }

  public async Task<DrugResponseDto> GetDrugByIdAsync(Guid id, CancellationToken ct = default)
  {
    var drug = await _drugRepository.GetDrugByIdAsync(id, ct) ?? throw new NotFoundException("Drug not found.");
    return ToDrugResponse(drug);
  }

  public async Task<List<DrugResponseDto>> GetDrugByNameAsync(string name, CancellationToken ct = default)
  {
    var drugs = await _drugRepository.GetDrugByNameAsync(name, ct);

    return drugs.Select(ToDrugResponse).ToList();
  }

  public async Task<List<DrugResponseDto>> GetDrugsByGenericNameAsync(string genericName, CancellationToken ct = default)
  {
    var drugs = await _drugRepository.GetDrugsByGenericNameAsync(genericName, ct);
    return drugs.Select(ToDrugResponse).ToList();
  }

  public async Task<List<DrugResponseDto>> GetNonPrescriptionDrugsAsync(CancellationToken ct = default)
  {
    var drugs = await _drugRepository.GetNonPrescriptionDrugsAsync(ct);
    return drugs.Select(ToDrugResponse).ToList();
  }

  public async Task UpdateDrugAsync(Guid id, UpdateDrugDto dto, CancellationToken ct = default)
  {
    var drug = await _drugRepository.GetDrugByIdAsync(id) ?? throw new NotFoundException("Drug not found.");

    if (await _drugRepository.CheckNameExistAsync(dto.Name, id, ct))
      throw new ConflictException($"Drug with name: {dto.Name} already exist.");

    drug.CompanyName = dto.CompanyName;
    drug.GenericName = dto.GenericName;
    drug.Price = dto.Price;
    drug.TradeName = dto.Name;
    drug.ReorderLevel = dto.ReorderLevel;
    drug.RequiresPrescription = dto.RequirePrescription;

    _drugRepository.UpdateDrug(drug);
    await _uow.SaveChangesAsync(ct);
  }


  private DrugResponseDto ToDrugResponse(Drug drug)
  {
    return new DrugResponseDto(drug.Id, drug.TradeName, drug.GenericName, drug.CompanyName, drug.Price, drug.ReorderLevel, drug.RequiresPrescription);
  }
}
