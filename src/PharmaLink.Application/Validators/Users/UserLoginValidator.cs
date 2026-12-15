using FluentValidation;
using PharmaLink.Application.DTOs.Auth;

namespace PharmaLink.Application.Validators.Users;

public class UserLoginValidator : AbstractValidator<LoginDto>
{
    public UserLoginValidator()
    {
        RuleFor(x => x.UserName).NotEmpty().WithMessage("Username is required.");
        RuleFor(x => x.Password).NotEmpty();
    }
}
