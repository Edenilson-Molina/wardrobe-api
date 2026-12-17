using FluentValidation;
using Wardrobe.Application.Dtos.Materiales;

namespace Wardrobe.Application.Validators.Materiales;

public class AsignarMaterialPrendaValidator : AbstractValidator<AsignarMaterialPrendaRequest>
{
    public AsignarMaterialPrendaValidator()
    {
        RuleFor(x => x.CompraMaterialDetalleId)
            .NotEmpty().WithMessage("Debes seleccionar un material de compra.");

        RuleFor(x => x.PedidoPrendaId)
            .NotEmpty().WithMessage("Debes seleccionar una prenda del pedido.");

        RuleFor(x => x.CantidadAsignada)
            .GreaterThan(0).WithMessage("La cantidad asignada debe ser mayor a cero.");

        RuleFor(x => x.CargoCliente)
            .GreaterThanOrEqualTo(0).WithMessage("El cargo al cliente no puede ser negativo.");

        RuleFor(x => x.Notas)
            .MaximumLength(400).WithMessage("Las notas no pueden superar 400 caracteres.");
    }
}
