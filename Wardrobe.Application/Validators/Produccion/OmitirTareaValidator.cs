using FluentValidation;
using Wardrobe.Application.Dtos.Produccion;

namespace Wardrobe.Application.Validators.Produccion;

public class OmitirTareaValidator : AbstractValidator<OmitirTareaRequest>
{
    public OmitirTareaValidator()
    {
        RuleFor(x => x.Motivo)
            .NotEmpty().WithMessage("Debes indicar el motivo para omitir la actividad.")
            .MaximumLength(400).WithMessage("El motivo no puede superar 400 caracteres.");
    }
}
