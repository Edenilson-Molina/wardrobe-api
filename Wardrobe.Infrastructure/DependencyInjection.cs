using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Common;
using Wardrobe.Core.Interfaces;
using Wardrobe.Infrastructure.Persistence;
using Wardrobe.Infrastructure.Persistence.Repositories;
using Wardrobe.Infrastructure.Security;
using Wardrobe.Infrastructure.Services;

namespace Wardrobe.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        var rawConnection = Environment.GetEnvironmentVariable("DATABASE_URL")
            ?? configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(rawConnection))
        {
            throw new InvalidOperationException("No se encontró la cadena de conexión a la base de datos.");
        }

        var connectionString = ParsePostgreSqlConnectionString(rawConnection);

        services.AddDbContextPool<WardrobeDbContext>(options =>
        {
            options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                npgsqlOptions.MigrationsAssembly(typeof(WardrobeDbContext).Assembly.FullName);
                npgsqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorCodesToAdd: null);
            });

            if (environment.IsDevelopment())
            {
                options.EnableSensitiveDataLogging();
                options.EnableDetailedErrors();
                options.LogTo(Console.WriteLine, LogLevel.Information);
            }
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IClienteRepository, ClienteRepository>();
        services.AddScoped<ITipoPrendaRepository, TipoPrendaRepository>();
        services.AddScoped<ICotizacionRepository, CotizacionRepository>();
        services.AddScoped<IPedidoRepository, PedidoRepository>();
        services.AddScoped<IPagoRepository, PagoRepository>();
        services.AddScoped<IMaterialRepository, MaterialRepository>();
        services.AddScoped<ITareaProduccionRepository, TareaProduccionRepository>();
        services.AddScoped<IPlanificacionRepository, PlanificacionRepository>();
        services.AddScoped<INotificacionRepository, NotificacionRepository>();
        services.AddScoped<IFichaPedidoPdfGenerator, FichaPedidoPdfGenerator>();

        services.Configure<JwtSettings>(opts =>
        {
            var section = configuration.GetSection(JwtSettings.SectionName);
            opts.SecretKey = section["SecretKey"] ?? opts.SecretKey;
            opts.Issuer = section["Issuer"] ?? opts.Issuer;
            opts.Audience = section["Audience"] ?? opts.Audience;
            if (int.TryParse(section["ExpirationMinutes"], out var mins))
            {
                opts.ExpirationMinutes = mins;
            }
        });
        services.AddSingleton<IPasswordHasherService, PasswordHasherService>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddSingleton<ITokenRevocationService, TokenRevocationService>();

        return services;
    }

    /// <summary>
    /// Convierte cadenas con formato URI (postgres:// o postgresql://) a formato de conexión estándar de Npgsql.
    /// Si ya es una cadena clave-valor estándar, la retorna sin cambios.
    /// </summary>
    private static string ParsePostgreSqlConnectionString(string connectionString)
    {
        if (connectionString.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) ||
            connectionString.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
        {
            var uri = new Uri(connectionString);
            var userInfo = uri.UserInfo.Split(':');
            var builder = new NpgsqlConnectionStringBuilder
            {
                Host = uri.Host,
                Port = uri.Port > 0 ? uri.Port : 5432,
                Username = userInfo.Length > 0 ? Uri.UnescapeDataString(userInfo[0]) : string.Empty,
                Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : string.Empty,
                Database = uri.AbsolutePath.TrimStart('/'),
                SslMode = SslMode.Prefer
            };
            return builder.ToString();
        }

        return connectionString;
    }
}
