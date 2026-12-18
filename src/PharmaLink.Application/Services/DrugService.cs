using PharmaLink.Application.DTOs.Common;
using PharmaLink.Application.DTOs.Drugs;
using PharmaLink.Application.Interfaces;
using PharmaLink.Domain.Entities;
using PharmaLink.Domain.Exceptions;

namespace PharmaLink.Application.Services;

public class DrugService : IDrugService
{
  private readonly IDrugRepository _drugRepository;
  private readonly IUnitOfWork _uow;
  private const int MaxPageSize = 100;
  private static readonly string[] AllowedSortFields = ["name", "price", "generic"];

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

    var inStock = await _drugRepository.GetInStockBatchesAsync(drug.Id, ct);

    if (inStock.Count > 0)
    {
      var totalQuantity = inStock.Sum(b => b.Quantity);

      var branches = string.Join(", ", inStock.Select(b => b.Branch.Name).Distinct());

      throw new ConflictException($"Cannot delete {drug.TradeName}: {totalQuantity} unit(s) in stock at {branches}.");
    }

    _drugRepository.DeleteDrug(drug);

    await _uow.SaveChangesAsync(ct);
  }

  public async Task UpdateDrugAsync(Guid id, UpdateDrugDto dto, CancellationToken ct = default)
  {
    var drug = await _drugRepository.GetDrugByIdAsync(id, ct) ?? throw new NotFoundException("Drug not found.");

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

  public async Task<DrugResponseDto> GetDrugByIdAsync(Guid id, CancellationToken ct = default)
  {
    var drug = await _drugRepository.GetDrugByIdAsync(id, ct) ?? throw new NotFoundException("Drug not found.");
    return ToDrugResponse(drug);
  }

  public async Task<PagedResult<DrugResponseDto>> GetAllDrugsAsync(string? search, string? generic, int pageSize, int pageNumber, string sortBy, string sortDir, CancellationToken ct = default)
  {
    (pageSize, pageNumber) = NormalizePaging(pageSize, pageNumber);

    (sortBy, sortDir) = NormalizeSort(sortBy, sortDir);

    var (count, drugs) = await _drugRepository.GetPagedAsync(pageSize, pageNumber, search, generic, sortBy, sortDir, ct);

    return new PagedResult<DrugResponseDto>()
    {
      Data = [.. drugs.Select(ToDrugResponse)],
      PageNumber = pageNumber,
      PageSize = pageSize,
      TotalCount = count
    };
  }

  public async Task<PagedResult<DrugResponseDto>> GetNonPrescriptionDrugsAsync(int pageSize, int pageNumber, string sortBy, string sortDir, CancellationToken ct = default)
  {
    (pageSize, pageNumber) = NormalizePaging(pageSize, pageNumber);

    (sortBy, sortDir) = NormalizeSort(sortBy, sortDir);

    var (count, drugs) = await _drugRepository.GetNonPrescriptionDrugsAsync(pageSize, pageNumber, null, null, sortBy, sortDir, ct);

    return new PagedResult<DrugResponseDto>()
    {
      Data = [.. drugs.Select(ToDrugResponse)],
      PageNumber = pageNumber,
      PageSize = pageSize,
      TotalCount = count
    };
  }

  // Helper Methods
  private static DrugResponseDto ToDrugResponse(Drug drug)
  {
    return new DrugResponseDto(drug.Id, drug.TradeName, drug.GenericName, drug.CompanyName, drug.Price, drug.ReorderLevel, drug.RequiresPrescription);
  }

  private static (int pageSize, int pageNumber) NormalizePaging(int pageSize, int pageNumber)
  {
    return (Math.Clamp(pageSize, 10, MaxPageSize), Math.Max(1, pageNumber));
  }

  private static (string sortBy, string sortDir) NormalizeSort(string? sortBy, string? sortDir)
  {
    var field = string.IsNullOrWhiteSpace(sortBy) ? "name" : sortBy.Trim().ToLowerInvariant();

    if (!AllowedSortFields.Contains(field))
      throw new BadRequestException($"Unknown sort by '{sortBy}'. Allowed Values: {string.Join(", ", AllowedSortFields)}.");

    var dir = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase) ? "desc" : "asc";

    return (field, dir);
  }
}
