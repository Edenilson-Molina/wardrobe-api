using FluentValidation;
using Wardrobe.Application.Dtos.Produccion;

namespace Wardrobe.Application.Validators.Produccion;

public class CorregirSesionValidator : AbstractValidator<CorregirSesionRequest>
{
    public CorregirSesionValidator()
    {
        RuleFor(x => x.NuevoFin)
            .GreaterThan(x => x.NuevoInicio)
            .WithMessage("La hora final debe ser posterior a la hora inicial.");

        RuleFor(x => x.Motivo)
            .NotEmpty().WithMessage("Debes indicar el motivo de la corrección.")
            .MaximumLength(400).WithMessage("El motivo no puede superar 400 caracteres.");
    }
}
