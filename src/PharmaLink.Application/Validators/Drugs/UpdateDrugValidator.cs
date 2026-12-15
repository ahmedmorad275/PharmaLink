using System;
using FluentValidation;
using PharmaLink.Application.DTOs.Drugs;

namespace PharmaLink.Application.Validators.Drugs;

public class UpdateDrugValidator : AbstractValidator<UpdateDrugDto>
{
    public UpdateDrugValidator()
    {
        RuleFor(d => d.Name).NotEmpty().WithMessage("Drug Name can't be empty.")
            .MaximumLength(250).WithMessage("Drug name is too long.");

        RuleFor(d => d.CompanyName).NotEmpty().WithMessage("Company Name can't be empty.")
            .MaximumLength(250).WithMessage("Company name is too long.");

        RuleFor(d => d.GenericName).NotEmpty().WithMessage("Generic Name can't be empty.")
        .MaximumLength(250).WithMessage("Generic name is too long.");

        RuleFor(d => d.Price).GreaterThan(0).WithMessage("Drug price must be positive.");

        RuleFor(d => d.ReorderLevel).GreaterThanOrEqualTo(0).WithMessage("Reorder level can't be negative.");
    }
}
