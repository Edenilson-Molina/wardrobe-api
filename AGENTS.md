# AGENTS.md — Estándares de Desarrollo (`wardrobe-api`)

Este documento define las convenciones de arquitectura, código, validación y flujo de trabajo para el repositorio backend **Atelier Elmer / Wardrobe API** (`.NET 10`, Clean Architecture, solución `WardrobeSystem.slnx`).

---

## 1. Arquitectura y Estructura del Proyecto

Respetar estrictamente la separación de responsabilidades entre las cuatro capas:

- `Wardrobe.Core/` *(Dominio)*
  - `Common/`: Clases base (`BaseEntity`) e interfaces transversales (`IUnitOfWork`).
  - `Entities/`: Entidades y agregados de dominio.
  - `Enums/`: Enumeraciones de dominio (estados de cotización, estados de pedido, etc.).
  - `Exceptions/`: Excepciones de dominio e invariantes de negocio.
  - `Interfaces/`: Contratos de repositorios.
  - `Security/`: Utilidades o contratos de seguridad de dominio.
- `Wardrobe.Application/` *(Aplicación)*
  - `DTOs/`: Contratos de entrada (`Requests`) y salida (`Responses`) separados por módulo.
  - `Services/` e interfaces: Casos de uso y reglas de orquestación.
  - `Mappings/`: Mapeos entre entidades y DTOs.
  - `Validators/`: Validadores con **FluentValidation** para cada request.
- `Wardrobe.Infrastructure/` *(Infraestructura)*
  - `Persistence/`: `DbContext`, configuraciones Fluent API, repositorios y migraciones de Entity Framework Core.
- `Wardrobe.API/` *(Presentación)*
  - `Controllers/`: Controladores REST delgados (`AuthController`, `CatalogoController`, `ClientesController`, `CotizacionesController`, `HealthController`, `PedidosController`).
  - `Middlewares/`: Manejo centralizado de excepciones (`ExceptionHandlingMiddleware`).

---

## 2. Estándares de Código y Negocio

### Controladores y Contratos HTTP
- Mantener los controladores delgados: reciben la petición, delegan al servicio de `Wardrobe.Application` y retornan el código HTTP apropiado.
- No colocar lógica de negocio ni consultas directas de `DbContext` dentro de los controladores.
- Mantener consistencia en los DTOs de respuesta para no romper los contratos consumidos por `wardrobe-react`.

### Validación y Manejo de Errores
- Toda validación de entrada debe vivir en `Wardrobe.Application` usando **FluentValidation**.
- Las reglas e invariantes de negocio deben validarse en entidades/servicios de dominio y lanzar excepciones de dominio manejadas por `ExceptionHandlingMiddleware` con mensajes claros para el cliente.

### Persistencia y Migraciones
- Configurar relaciones, índices y conversiones mediante Fluent API en `Wardrobe.Infrastructure`.
- Si se modifican entidades persistidas, generar la migración correspondiente y verificar que aplique limpiamente.

### Limpieza y Verificación
- No incluir códigos internos de especificación o requerimientos (`DEC-*`, `RF-*`, etc.) en comentarios del código fuente.
- **Antes de cerrar cualquier cambio:** ejecutar `dotnet build` sobre `WardrobeSystem.slnx` y confirmar que compila sin errores (y ejecutar las pruebas si aplican).

---

## 3. Control de Versiones (Git)

- Realizar **commits granulares** y descriptivos por módulo, endpoint o corrección específica (evitar un único commit masivo que mezcle cambios distintos).
- Verificar compilación y pruebas antes de hacer `commit` y `push`.
