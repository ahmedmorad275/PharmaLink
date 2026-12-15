namespace PharmaLink.Application.DTOs.Drugs;

public record AddDrugDto(string Name, string GenericName, string CompanyName, decimal Price, int ReorderLevel, bool RequirePrescription);

public record UpdateDrugDto(string Name, string GenericName, string CompanyName, decimal Price, int ReorderLevel, bool RequirePrescription);

public record DrugResponseDto(Guid Id, string Name, string GenericName, string CompanyName, decimal Price, int ReorderLevel, bool RequirePrescription);