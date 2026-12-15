using System;
using FluentValidation;
using PharmaLink.Application.DTOs.Auth;

namespace PharmaLink.Application.Validators.Users;

public class UserRegisterValidator : AbstractValidator<RegisterDto>
{
    public UserRegisterValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("Username is required.")
            .MaximumLength(50).WithMessage("Username is too long.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8).WithMessage("Password must be at least 8 characters.");

        RuleFor(x => x.FullName).NotEmpty()
            .MinimumLength(3).WithMessage("Name is too short.");
    }
}
