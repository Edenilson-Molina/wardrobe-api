using FluentValidation;
using Wardrobe.Application.Dtos.Auth;

namespace Wardrobe.Application.Validators;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.UserNameOrEmail)
            .NotEmpty().WithMessage("Debe ingresar su usuario o correo electrónico.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Debe ingresar su contraseña.");
    }
}
