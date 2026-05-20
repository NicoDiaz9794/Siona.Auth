# Changelog

## Versión 2.2.0 - 2026-05-20
### Added
- **Global Exception Handler**: Middleware centralizado que captura excepciones no manejadas y devuelve respuestas `ProblemDetails` (RFC 7807) con códigos HTTP apropiados (400, 401, 404, 409, 500).
- **Health Checks avanzados**: Verificación de salud de SQL Server y del microservicio de Auditoría mediante `AspNetCore.HealthChecks.SqlServer` y `AspNetCore.HealthChecks.Uris`. El endpoint `GET /health` retorna detalle por componente (status, duración, errores).
- **Tests de integración**: 8 tests nuevos con `WebApplicationFactory`, base de datos InMemory y autenticación simulada. Cubren los endpoints `login`, `user`, `session`, `health` y root.
- **Tests unitarios adicionales**: 11 tests nuevos para cubrir edge cases (sesión inexistente, sesión ya cerrada, usuario no autenticado, usuario inactivo, campos actualizados, claims vacíos).
- **Constantes `LogoutReason`**: Clase de constantes que reemplaza strings mágicos en la lógica de cierre de sesión.
- **`appsettings.json` base**: Archivo plantilla con estructura vacía para onboarding de nuevos desarrolladores.

### Changed
- **Middleware de sesión reordenado**: `SessionTimeoutMiddleware` ahora se ejecuta después de `UseAuthentication` / `UseAuthorization`, garantizando que `context.User` esté autenticado.
- **Serilog lee desde configuración**: Se reemplazó la configuración hardcodeada por `ReadFrom.Configuration()` para respetar la sección `Serilog` del `appsettings`.
- **`IpAddress` como propiedad computada**: Se cambió de campo `readonly` en el constructor a propiedad que se resuelve por cada request, evitando problemas de ciclo de vida.
- **FluentValidation conectado al controller**: Los validators `UserDtoValidator`, `SessionDtoValidator` y `LogoutDtoValidator` ahora se inyectan y ejecutan en `AuthController`.
- **`EndSession` usa `[FromBody]`**: Se reemplazaron los query params por body JSON, evitando exponer datos sensibles en la URL y logs del servidor.
- **`HealthController` mejorado**: Ahora usa `HealthCheckService` nativo de ASP.NET Core con respuesta JSON detallada y código 503 cuando algún componente falla.
- **Actualización del stack a .NET 10 y Mapster** reflejada en documentación.

### Fixed
- **`AuditService` con manejo de errores**: Se agregó `try-catch` con `ILogger` para que fallos en el servicio de auditoría no interrumpan operaciones principales (login, logout, etc.).
- **Query de sesiones activas corregida**: `GetActiveSessionsByUserIdAsync` filtraba `SessionEnd != null` (sesiones terminadas); corregido a `SessionEnd == null` (sesiones activas).
- **Eliminado `;` suelto** en `Program.cs`.

---

## Versión 2.1.0 - 2026-05-11
### Added
- Se agregó el campo `LastActivity` para el manejo y seguimiento de sesiones de usuario.

### Changed
- Migración de mapeo de objetos desde AutoMapper hacia Mapster.
- Actualización de la base del proyecto para compatibilidad con .NET 10.
- Actualización de paquetes y configuraciones del proyecto (incluyendo dependencias de pruebas y ajustes de logging).
- Estandarización del nombre de la entidad de sesión de `User_Sessions` a `UserSessions`.

### Fixed
- Correcciones en la implementación de Mapster para garantizar el mapeo correcto.
- Correcciones y regeneración de migraciones de Entity Framework Core.

---

## Versión 2.0.1 - 2025-10-04
### Fixed
- Corrección en la obtención de la IP del usuario.

---

## Versión 2.0.0 - 2025-09-24
### Added
- Recorrido (tour) en los módulos del aplicativo.
- Nueva base de Q&A para el agente de PPC.

### Fixed
- Corrección del documento de Seguridad y privacidad.
- Corrección de filtros y paginación en el módulo de auditoría.
- Corrección de respuestas con contexto anterior en el agente de Tax.
- Corrección del funcionamiento del módulo de auditoría.

---

## Versión 1.0.0 - 2025-09-03
### Added
- Nueva visualización de respuestas en el primer filtro de Q&A (hasta 3 respuestas).
- Módulo de notas de versión.
- Nueva base de Q&A para el agente de PPC.
- Nueva base de Q&A para el agente de Riesgos.
- Documentos para entrenamiento de Siona GPT para Riesgos.
- Documentos para entrenamiento de Siona GPT para Tax.

### Fixed
- Corrección de botones en el módulo de Feedback.
- Corrección de respuestas con contexto anterior en todos los agentes.
- Corrección del funcionamiento del módulo de auditoría.
- Corrección del funcionamiento del módulo de cargue.
- Corrección del enlace a Seguridad y privacidad.

---


