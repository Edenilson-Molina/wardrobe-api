using FluentValidation;
using Wardrobe.Application.Dtos.Auth;

namespace Wardrobe.Application.Validators.Auth;

public class ActualizarMiPerfilRequestValidator : AbstractValidator<ActualizarMiPerfilRequest>
{
    public ActualizarMiPerfilRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(150);

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("El apellido es obligatorio.")
            .MaximumLength(150);

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El correo es obligatorio.")
            .EmailAddress().WithMessage("Ingresa un correo electrónico válido.")
            .MaximumLength(150);

        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("El usuario es obligatorio.")
            .MinimumLength(3).WithMessage("El usuario debe tener al menos 3 caracteres.")
            .MaximumLength(150)
            .Matches("^[a-zA-Z0-9._-]+$").WithMessage("Solo se permiten letras, números, punto, guion o guion bajo.");
    }
}

public class CambiarMiPasswordRequestValidator : AbstractValidator<CambiarMiPasswordRequest>
{
    public CambiarMiPasswordRequestValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty().WithMessage("Ingresa tu contraseña actual.");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("Ingresa la nueva contraseña.")
            .MinimumLength(6).WithMessage("La nueva contraseña debe tener al menos 6 caracteres.");
    }
}
