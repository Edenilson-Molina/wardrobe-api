using FluentValidation;
using Wardrobe.Application.Dtos.Cotizaciones;

namespace Wardrobe.Application.Validators;

public class CrearCotizacionDetalleRequestValidator : AbstractValidator<CrearCotizacionDetalleRequest>
{
    public CrearCotizacionDetalleRequestValidator()
    {
        RuleFor(x => x.DestinatarioId).NotEmpty();
        RuleFor(x => x.TipoPrendaId).NotEmpty();
        RuleFor(x => x.Cantidad).GreaterThan(0);
        RuleFor(x => x.CostoMaterialesReal).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Notas).MaximumLength(500);
    }
}

public class CrearCotizacionRequestValidator : AbstractValidator<CrearCotizacionRequest>
{
    public CrearCotizacionRequestValidator()
    {
        RuleFor(x => x.ClienteId).NotEmpty();
        RuleFor(x => x.MargenMaterialesPorcentaje).GreaterThanOrEqualTo(0).LessThanOrEqualTo(500);
        RuleFor(x => x.Observaciones).MaximumLength(600);
        RuleFor(x => x.Detalles)
            .NotEmpty()
            .WithMessage("La cotización debe incluir al menos una prenda.");
        RuleForEach(x => x.Detalles).SetValidator(new CrearCotizacionDetalleRequestValidator());
    }
}

public class CambiarEstadoCotizacionRequestValidator : AbstractValidator<CambiarEstadoCotizacionRequest>
{
    public CambiarEstadoCotizacionRequestValidator()
    {
        RuleFor(x => x.Estado).IsInEnum();
    }
}

public class ConvertirCotizacionAPedidoRequestValidator : AbstractValidator<ConvertirCotizacionAPedidoRequest>
{
    public ConvertirCotizacionAPedidoRequestValidator()
    {
        RuleFor(x => x.FechaPrometida).NotEmpty();
        RuleFor(x => x.AnticipoAcordado).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Observaciones).MaximumLength(600);
    }
}
