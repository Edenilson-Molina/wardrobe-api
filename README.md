# Wardrobe API — Plantilla base (.NET 10 + Clean Architecture)

Plantilla backend en **.NET 10 / ASP.NET Core Web API** con **Clean Architecture**, **PostgreSQL**, **Entity Framework Core**, **autenticación JWT**, **autorización por permisos granulares**, **manejo uniforme de errores** y soporte para **Docker Compose**.

## Arquitectura

- **`Wardrobe.Core`**: entidades base (`Usuario`, `Rol`, `Permiso`, `UsuarioRol`, `RolPermiso`), `BaseEntity`, `IUnitOfWork`, excepciones de dominio (`DomainException`, `NotFoundException`, `ForbiddenException`), interfaces de repositorio y constantes de seguridad (`PermisosSistema`, `RolesSistema`).
- **`Wardrobe.Application`**: casos de uso (`AuthService`), contratos (`Dtos`), interfaces, validaciones (`FluentValidation`) e inyección de dependencias.
- **`Wardrobe.Infrastructure`**: `WardrobeDbContext`, configuraciones Fluent API, `UnitOfWork`, migraciones de EF Core (`InitialSecurity`), hashing PBKDF2-SHA256 (`PasswordHasherService`), emisión JWT HS256 (`JwtTokenService`) e inicializador idempotente (`SecuritySeeder`).
- **`Wardrobe.API`**: controladores (`HealthController`, `AuthController`), `JwtAuthenticationHandler`, autorización por atributo `[TienePermiso(...)]`, `ExceptionHandlingMiddleware`, CORS y Swagger.

## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/) (para ejecución/compilación local)
- [Docker y Docker Compose](https://www.docker.com/)

## Levantar con Docker Compose

Desde la carpeta `wardrobe-api/`:

- **Build estándar (compilación en contenedor):**
  ```powershell
  docker compose up -d --build
  ```

- **Modo desarrollo con hot-reload (`dotnet watch`):**
  ```powershell
  docker compose -f docker-compose.yml -f docker-compose.dev.yml up -d
  ```

Esto levanta:
- **`wardrobe-postgres`**: PostgreSQL 16 (`localhost:5432`, base `wardrobe_db`).
- **`wardrobe-api`**: API REST expuesta en `http://localhost:5011` (Swagger en `http://localhost:5011/swagger`).

Al iniciar, la API aplica automáticamente las migraciones pendientes (`MigrateAsync`) y ejecuta `SecuritySeeder.SeedAsync` para crear roles, permisos y el usuario inicial de desarrollo:

- **Usuario:** `admin` (o `admin@wardrobe.local`)
- **Contraseña:** `Admin123!`

## Endpoints iniciales

| Método | Ruta | Descripción | Acceso |
| --- | --- | --- | --- |
| `GET` | `/health` | Estado de salud de la API | Público |
| `POST` | `/api/auth/login` | Inicia sesión (`userNameOrEmail`, `password`) y devuelve JWT | Público |
| `GET` | `/api/auth/me` | Devuelve perfil, roles y permisos del usuario autenticado | Bearer JWT |

## Uso como plantilla

La rama `template` conserva esta base limpia de seguridad, infraestructura y arquitectura sin lógica de negocio específica. Para iniciar un proyecto nuevo o mantener la plantilla intacta, trabaja tus funcionalidades sobre `master` (o `main`) sin modificar `template`.
