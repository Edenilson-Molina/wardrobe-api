using FluentValidation;
using Wardrobe.Application.Dtos.Pedidos;

namespace Wardrobe.Application.Validators.Pedidos;

public class AgregarObservacionPedidoValidator : AbstractValidator<AgregarObservacionPedidoRequest>
{
    public AgregarObservacionPedidoValidator()
    {
        RuleFor(x => x.Contenido)
            .NotEmpty().WithMessage("La observación es obligatoria.")
            .MaximumLength(600).WithMessage("La observación no puede superar 600 caracteres.");
    }
}
