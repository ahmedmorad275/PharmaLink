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

    public async Task AddDrugAsync(AddDrugDto dto, CancellationToken ct = default)
    {
        var existDrug = await _drugRepository.GetDrugByNameAsync(dto.Name);
        if (existDrug is not null) throw new ConflictException($"Drug with name: {dto.Name} already exist.");
        var drug = new Drug()
        {
            CompanyName = dto.CompanyName,
            GenericName = dto.GenericName,
            Price = dto.Price,
            TradeName = dto.Name,
            IsDeleted = false
        };
        await _drugRepository.AddDrugAsync(drug);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task DeleteDrugAsync(Guid id, CancellationToken ct = default)
    {
        var drug = await _drugRepository.GetDrugByIdAsync(id) ?? throw new NotFoundException("Drug not found.");

        _drugRepository.DeleteDrug(drug);

        await _uow.SaveChangesAsync(ct);
    }

    public async Task<List<DrugResponseDto>> GetAllDrugsAsync(CancellationToken ct = default)
    {
        var drugs = await _drugRepository.GetAllDrugsAsync();
        return drugs.Select(ToDrugResponse).ToList();
    }

    public async Task<DrugResponseDto> GetDrugByIdAsync(Guid id, CancellationToken ct = default)
    {
        var drug = await _drugRepository.GetDrugByIdAsync(id) ?? throw new NotFoundException("Drug not found.");
        return ToDrugResponse(drug);
    }

    public async Task<DrugResponseDto> GetDrugByNameAsync(string name, CancellationToken ct = default)
    {
        var drug = await _drugRepository.GetDrugByNameAsync(name) ?? throw new NotFoundException("Drug not found.");

        return ToDrugResponse(drug);
    }

    public async Task<List<DrugResponseDto>> GetDrugsByGenericNameAsync(string genericName, CancellationToken ct = default)
    {
        var drugs = await _drugRepository.GetDrugsByGenericNameAsync(genericName);
        return drugs.Select(ToDrugResponse).ToList();
    }

    public async Task<List<DrugResponseDto>> GetNonPrescriptionDrugsAsync(CancellationToken ct = default)
    {
        var drugs = await _drugRepository.GetNonPrescriptionDrugsAsync();
        return drugs.Select(ToDrugResponse).ToList();
    }

    public async Task UpdateDrugAsync(Guid id, UpdateDrugDto dto, CancellationToken ct = default)
    {
        var drug = await _drugRepository.GetDrugByIdAsync(id) ?? throw new NotFoundException("Drug not found.");
        drug.CompanyName = dto.CompanyName;
        drug.GenericName = dto.GenericName;
        drug.Price = dto.Price;
        drug.TradeName = dto.Name;
        _drugRepository.UpdateDrug(drug);
        await _uow.SaveChangesAsync(ct);
    }


    private DrugResponseDto ToDrugResponse(Drug drug)
    {
        return new DrugResponseDto(drug.Id, drug.TradeName, drug.GenericName, drug.CompanyName, drug.Price, drug.RequiresPrescription);
    }
}
