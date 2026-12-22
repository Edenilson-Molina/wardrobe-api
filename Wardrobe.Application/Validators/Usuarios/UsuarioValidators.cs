using FluentValidation;
using Wardrobe.Application.Dtos.Usuarios;

namespace Wardrobe.Application.Validators.Usuarios;

public class CrearUsuarioRequestValidator : AbstractValidator<CrearUsuarioRequest>
{
    public CrearUsuarioRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(150);

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("El apellido es obligatorio.")
            .MaximumLength(150);

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El correo es obligatorio.")
            .EmailAddress().WithMessage("El formato del correo no es válido.")
            .MaximumLength(150);

        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("El nombre de usuario es obligatorio.")
            .MinimumLength(3).WithMessage("El usuario debe tener al menos 3 caracteres.")
            .MaximumLength(150)
            .Matches("^[a-zA-Z0-9._-]+$").WithMessage("El usuario solo puede contener letras, números, punto, guion o guion bajo.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es obligatoria.")
            .MinimumLength(6).WithMessage("La contraseña debe tener al menos 6 caracteres.");

        RuleFor(x => x.Roles)
            .NotEmpty().WithMessage("Debes asignar al menos un rol.");
    }
}

public class ActualizarUsuarioRequestValidator : AbstractValidator<ActualizarUsuarioRequest>
{
    public ActualizarUsuarioRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(150);

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("El apellido es obligatorio.")
            .MaximumLength(150);

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El correo es obligatorio.")
            .EmailAddress().WithMessage("El formato del correo no es válido.")
            .MaximumLength(150);

        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("El nombre de usuario es obligatorio.")
            .MinimumLength(3).WithMessage("El usuario debe tener al menos 3 caracteres.")
            .MaximumLength(150)
            .Matches("^[a-zA-Z0-9._-]+$").WithMessage("El usuario solo puede contener letras, números, punto, guion o guion bajo.");

        RuleFor(x => x.Roles)
            .NotEmpty().WithMessage("Debes asignar al menos un rol.");
    }
}

public class CambiarPasswordUsuarioRequestValidator : AbstractValidator<CambiarPasswordUsuarioRequest>
{
    public CambiarPasswordUsuarioRequestValidator()
    {
        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("La nueva contraseña es obligatoria.")
            .MinimumLength(6).WithMessage("La contraseña debe tener al menos 6 caracteres.");
    }
}
