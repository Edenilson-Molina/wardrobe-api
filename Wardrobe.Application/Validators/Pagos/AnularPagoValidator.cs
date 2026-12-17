using FluentValidation;
using Wardrobe.Application.Dtos.Pagos;

namespace Wardrobe.Application.Validators.Pagos;

public class AnularPagoValidator : AbstractValidator<AnularPagoRequest>
{
    public AnularPagoValidator()
    {
        RuleFor(x => x.Motivo)
            .NotEmpty().WithMessage("Debes indicar el motivo de la anulación.")
            .MaximumLength(400).WithMessage("El motivo no puede superar 400 caracteres.");
    }
}
