using FluentValidation;
using Wardrobe.Application.Dtos.Pagos;

namespace Wardrobe.Application.Validators.Pagos;

public class RegistrarPagoValidator : AbstractValidator<RegistrarPagoRequest>
{
    public RegistrarPagoValidator()
    {
        RuleFor(x => x.Monto)
            .GreaterThan(0).WithMessage("El monto del pago debe ser mayor a cero.");

        RuleFor(x => x.Tipo)
            .IsInEnum().WithMessage("El tipo de pago no es válido.");

        RuleFor(x => x.Metodo)
            .IsInEnum().WithMessage("El método de pago no es válido.");

        RuleFor(x => x.Referencia)
            .MaximumLength(100).WithMessage("La referencia no puede superar 100 caracteres.");

        RuleFor(x => x.Observaciones)
            .MaximumLength(400).WithMessage("Las observaciones no pueden superar 400 caracteres.");
    }
}
