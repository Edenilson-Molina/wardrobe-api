using FluentValidation;
using Wardrobe.Application.Dtos.Planificacion;

namespace Wardrobe.Application.Validators.Planificacion;

public class ActualizarCapacidadValidator : AbstractValidator<ActualizarCapacidadRequest>
{
    public ActualizarCapacidadValidator()
    {
        RuleFor(x => x.CapacidadPuntosSemanal)
            .GreaterThan(0).WithMessage("La capacidad semanal de puntos debe ser mayor a 0.");

        RuleFor(x => x.MetaPrendasSemanal)
            .GreaterThan(0).WithMessage("La meta semanal de prendas debe ser mayor a 0.");

        RuleFor(x => x.PuntosBasica)
            .GreaterThan(0).WithMessage("Los puntos de complejidad básica deben ser mayores a 0.");

        RuleFor(x => x.PuntosMedia)
            .GreaterThan(0).WithMessage("Los puntos de complejidad media deben ser mayores a 0.");

        RuleFor(x => x.PuntosAlta)
            .GreaterThan(0).WithMessage("Los puntos de complejidad alta deben ser mayores a 0.");

        RuleFor(x => x.MinutosBasica)
            .GreaterThan(0).WithMessage("Los minutos estimados de complejidad básica deben ser mayores a 0.");

        RuleFor(x => x.MinutosMedia)
            .GreaterThan(0).WithMessage("Los minutos estimados de complejidad media deben ser mayores a 0.");

        RuleFor(x => x.MinutosAlta)
            .GreaterThan(0).WithMessage("Los minutos estimados de complejidad alta deben ser mayores a 0.");
    }
}

public class ActualizarDisponibilidadesValidator : AbstractValidator<ActualizarDisponibilidadesRequest>
{
    public ActualizarDisponibilidadesValidator()
    {
        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("Debe enviar al menos un registro de disponibilidad.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.MinutosDisponibles)
                .GreaterThanOrEqualTo(0).WithMessage("Los minutos disponibles no pueden ser negativos.");
        });
    }
}

public class GenerarPlanSemanalValidator : AbstractValidator<GenerarPlanSemanalRequest>
{
    public GenerarPlanSemanalValidator()
    {
        RuleFor(x => x.CapacidadPuntos)
            .GreaterThan(0)
            .When(x => x.CapacidadPuntos.HasValue)
            .WithMessage("La capacidad de puntos debe ser mayor a 0.");

        RuleFor(x => x.MetaPrendas)
            .GreaterThan(0)
            .When(x => x.MetaPrendas.HasValue)
            .WithMessage("La meta de prendas debe ser mayor a 0.");

        RuleFor(x => x.Notas)
            .MaximumLength(500);
    }
}

public class ReprogramarBloqueValidator : AbstractValidator<ReprogramarBloqueRequest>
{
    public ReprogramarBloqueValidator()
    {
        RuleFor(x => x.MinutosPlanificados)
            .GreaterThan(0).WithMessage("Los minutos planificados deben ser mayores a 0.");

        RuleFor(x => x.Notas)
            .MaximumLength(300);
    }
}
