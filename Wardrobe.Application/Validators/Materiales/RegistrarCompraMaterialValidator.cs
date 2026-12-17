using FluentValidation;
using Wardrobe.Application.Dtos.Materiales;

namespace Wardrobe.Application.Validators.Materiales;

public class RegistrarCompraMaterialValidator : AbstractValidator<RegistrarCompraMaterialRequest>
{
    public RegistrarCompraMaterialValidator()
    {
        RuleFor(x => x.Proveedor)
            .NotEmpty().WithMessage("El proveedor es obligatorio.")
            .MaximumLength(150).WithMessage("El proveedor no puede superar 150 caracteres.");

        RuleFor(x => x.NumeroComprobante)
            .MaximumLength(80).WithMessage("El número de comprobante no puede superar 80 caracteres.");

        RuleFor(x => x.Observaciones)
            .MaximumLength(500).WithMessage("Las observaciones no pueden superar 500 caracteres.");

        RuleFor(x => x.Detalles)
            .NotEmpty().WithMessage("Debes registrar al menos un material en la compra.");

        RuleForEach(x => x.Detalles).ChildRules(det =>
        {
            det.RuleFor(d => d.NombreMaterial)
                .NotEmpty().WithMessage("El nombre del material es obligatorio.")
                .MaximumLength(150).WithMessage("El nombre del material no puede superar 150 caracteres.");

            det.RuleFor(d => d.Unidad)
                .NotEmpty().WithMessage("La unidad es obligatoria.")
                .MaximumLength(30).WithMessage("La unidad no puede superar 30 caracteres.");

            det.RuleFor(d => d.Cantidad)
                .GreaterThan(0).WithMessage("La cantidad debe ser mayor a cero.");

            det.RuleFor(d => d.CostoUnitarioReal)
                .GreaterThanOrEqualTo(0).WithMessage("El costo unitario no puede ser negativo.");
        });
    }
}
