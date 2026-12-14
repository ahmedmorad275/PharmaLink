namespace PharmaLink.Application.DTOs.Drugs;

public record AddDrugDto(string Name, string GenericName, string CompanyName, decimal Price);

public record UpdateDrugDto(string Name, string GenericName, string CompanyName, decimal Price);

public record DrugResponseDto(Guid Id, string Name, string GenericName, string CompanyName, decimal Price, bool RequirePrescription);