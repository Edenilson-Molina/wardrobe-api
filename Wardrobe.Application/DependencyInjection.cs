using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Wardrobe.Application.Interfaces;
using Wardrobe.Application.Services;

namespace Wardrobe.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<ICatalogoService, CatalogoService>();
        services.AddScoped<ICotizacionService, CotizacionService>();
        services.AddScoped<IPedidoService, PedidoService>();
        services.AddScoped<IPagoService, PagoService>();
        services.AddScoped<IMaterialService, MaterialService>();
        services.AddScoped<IProduccionService, ProduccionService>();
        services.AddScoped<IPlanificacionService, PlanificacionService>();
        services.AddScoped<IReportesService, ReportesService>();
        services.AddScoped<INotificacionesService, NotificacionesService>();
        services.AddScoped<IUsuariosService, UsuariosService>();

        return services;
    }
}
