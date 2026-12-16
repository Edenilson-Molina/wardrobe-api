using FluentValidation;
using Wardrobe.Application.Dtos.Catalogo;

namespace Wardrobe.Application.Validators;

public class ActualizarPrecioBaseValidator : AbstractValidator<ActualizarPrecioBaseRequest>
{
    public ActualizarPrecioBaseValidator()
    {
        RuleFor(x => x.PrecioBase)
            .GreaterThanOrEqualTo(0)
            .WithMessage("El precio base no puede ser negativo.");
    }
}

public class ActualizarEsquemaMedidaValidator : AbstractValidator<ActualizarEsquemaMedidaRequest>
{
    public ActualizarEsquemaMedidaValidator()
    {
        RuleFor(x => x.CamposRequeridos)
            .NotNull()
            .Must(c => c is not null && c.Count > 0)
            .WithMessage("Debe definir al menos un campo de medida requerido.");

        RuleFor(x => x.Unidad)
            .NotEmpty().WithMessage("Debe indicar la unidad de medida.")
            .MaximumLength(20);
    }
}
