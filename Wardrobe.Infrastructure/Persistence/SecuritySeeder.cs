using Microsoft.EntityFrameworkCore;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Security;

namespace Wardrobe.Infrastructure.Persistence;

/// <summary>
/// Inicializador idempotente de roles base, permisos granulares
/// y usuario administrador inicial para pruebas.
/// </summary>
public static class SecuritySeeder
{
    public static async Task SeedAsync(
        WardrobeDbContext context,
        IPasswordHasherService passwordHasher,
        CancellationToken cancellationToken = default)
    {
        // 1. Permisos del sistema
        var permisosExistentes = await context.Permisos
            .ToDictionaryAsync(p => p.Code, StringComparer.OrdinalIgnoreCase, cancellationToken);

        foreach (var (code, nombre) in PermisosSistema.Todos)
        {
            if (!permisosExistentes.ContainsKey(code))
            {
                var permiso = new Permiso(nombre, code);
                context.Permisos.Add(permiso);
                permisosExistentes[code] = permiso;
            }
        }

        // 2. Roles base del taller (01-vision-y-alcance.md)
        var definicionRoles = new Dictionary<string, (string Nombre, string[] Permisos)>
        {
            [RolesSistema.Administrador] = (
                "Administrador",
                PermisosSistema.Todos.Select(p => p.Code).ToArray()
            ),
            [RolesSistema.Sastre] = (
                "Sastre / responsable de producción",
                [
                    PermisosSistema.TiemposCorregir,
                    PermisosSistema.ActividadesOmitir,
                    PermisosSistema.PlanesConfirmar,
                    PermisosSistema.EntregasRegistrar
                ]
            ),
            [RolesSistema.Recepcion] = (
                "Recepción / ventas",
                [
                    PermisosSistema.PreciosEditar,
                    PermisosSistema.AnticiposExonerar,
                    PermisosSistema.EntregasRegistrar
                ]
            ),
            [RolesSistema.Operativo] = (
                "Usuario operativo",
                [
                    PermisosSistema.EntregasRegistrar
                ]
            )
        };

        var rolesExistentes = await context.Roles
            .Include(r => r.rolPermisos)
            .ToDictionaryAsync(r => r.Code, StringComparer.OrdinalIgnoreCase, cancellationToken);

        foreach (var (code, info) in definicionRoles)
        {
            if (!rolesExistentes.TryGetValue(code, out var rol))
            {
                rol = new Rol(info.Nombre, code);
                context.Roles.Add(rol);
                rolesExistentes[code] = rol;
            }

            foreach (var permisoCode in info.Permisos)
            {
                if (permisosExistentes.TryGetValue(permisoCode, out var permiso))
                {
                    rol.AsignarPermisos(permiso.Id);
                }
            }
        }

        // 3. Usuario administrador inicial para pruebas (si no existe)
        var adminExiste = await context.Usuarios
            .AnyAsync(u => u.UserName == "admin", cancellationToken);

        if (!adminExiste)
        {
            var admin = new Usuario(
                "Administrador",
                "Wardrobe",
                "admin@wardrobe.local",
                "admin",
                string.Empty);

            var hash = passwordHasher.HashPassword(admin, "Admin123!");
            admin = new Usuario(
                admin.Name,
                admin.LastName,
                admin.Email,
                admin.UserName,
                hash);

            admin.AsignarRol(rolesExistentes[RolesSistema.Administrador]);
            context.Usuarios.Add(admin);
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
