using FluentValidation;
using Wardrobe.Application.Dtos.Clientes;

namespace Wardrobe.Application.Validators;

public class CrearClienteValidator : AbstractValidator<CrearClienteRequest>
{
    public CrearClienteValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del cliente es obligatorio.")
            .MaximumLength(150);

        RuleFor(x => x.Genero)
            .NotNull().WithMessage("El género del cliente es obligatorio.");

        RuleFor(x => x.Telefono)
            .MaximumLength(30)
            .When(x => !string.IsNullOrWhiteSpace(x.Telefono));

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("El correo electrónico no tiene un formato válido.")
            .MaximumLength(150)
            .When(x => !string.IsNullOrWhiteSpace(x.Email));
    }
}

public class ActualizarClienteValidator : AbstractValidator<ActualizarClienteRequest>
{
    public ActualizarClienteValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del cliente es obligatorio.")
            .MaximumLength(150);

        RuleFor(x => x.Genero)
            .NotNull().WithMessage("El género del cliente es obligatorio.");

        RuleFor(x => x.Telefono)
            .MaximumLength(30)
            .When(x => !string.IsNullOrWhiteSpace(x.Telefono));

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("El correo electrónico no tiene un formato válido.")
            .MaximumLength(150)
            .When(x => !string.IsNullOrWhiteSpace(x.Email));
    }
}

public class CrearDestinatarioValidator : AbstractValidator<CrearDestinatarioRequest>
{
    public CrearDestinatarioValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del destinatario es obligatorio.")
            .MaximumLength(150);

        RuleFor(x => x.Genero)
            .NotNull().WithMessage("El género del destinatario es obligatorio.");

        RuleFor(x => x.Relacion)
            .MaximumLength(80)
            .When(x => !string.IsNullOrWhiteSpace(x.Relacion));
    }
}

public class RegistrarMedidaValidator : AbstractValidator<RegistrarMedidaRequest>
{
    public RegistrarMedidaValidator()
    {
        RuleFor(x => x.TipoPrendaId)
            .NotEmpty().WithMessage("Debe seleccionar un tipo de prenda válido.");

        RuleFor(x => x.Valores)
            .NotNull().WithMessage("Debe ingresar las medidas de la prenda.")
            .Must(v => v is not null && v.Count > 0)
            .WithMessage("Debe ingresar al menos una medida.");

        RuleFor(x => x.LugarToma)
            .NotEmpty().WithMessage("Debe indicar el lugar donde se tomaron las medidas.")
            .MaximumLength(80);
    }
}
