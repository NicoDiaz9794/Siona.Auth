# Siona.Auth – Sistema de Autenticación y Autorización

## Descripción del Proyecto

Siona.Auth es el microservicio de autenticación y autorización de la plataforma SIONA. Provee inicio de sesión federado con Azure Active Directory (OAuth 2.0 / OpenID Connect), emisión y validación de tokens JWT, administración de sesiones y endpoints protegidos para consumo por otros microservicios y aplicaciones frontend.

---

## Arquitectura del Sistema

### Patrón Arquitectónico

-   API REST con ASP.NET Core 10
-   Inversión de dependencias (DI) nativa de .NET
-   Capas de Controladores, Servicios, Repositorios, DTOs y Validaciones
-   Mapster para mapeo entre entidades y DTOs
-   Middleware centralizado para manejo de excepciones globales (`ProblemDetails`)
-   Health Checks nativos de ASP.NET Core (SQL Server + servicios externos)

### Stack Tecnológico

-   Backend: ASP.NET Core 10 (Web API)
-   Autenticación: Azure Active Directory (OAuth 2.0 / OIDC) con JWT Bearer
-   Base de datos: SQL Server con Entity Framework Core
-   Mapeo de objetos: Mapster
-   Documentación: Swagger / OpenAPI
-   Logging: Serilog (configurable desde appsettings)
-   Validaciones: FluentValidation
-   Pruebas: xUnit + Moq + WebApplicationFactory (unitarias e integración)
-   CI/CD: Azure Pipelines

---

## 📂 Estructura del Proyecto

```
Siona.Auth/
├── Controllers/                 # Endpoints públicos y protegidos
├── Data/
│   ├── Context/                 # DbContext y configuración EF Core
│   └── Repositories/
│       ├── Interfaces/
│       └── Implementations/     # Acceso a datos
├── Extensions/                  # Métodos de extensión (Claims, HttpContext)
├── Logs/                        # Salida de logs (Serilog)
├── Mappings/                    # Configuración de Mapster
├── Middleware/                  # GlobalExceptionMiddleware, SessionTimeoutMiddleware
├── Migrations/                  # Migraciones EF Core
├── Models/
│   ├── Configurations/          # Options Pattern (MicrosoftGraphOptions)
│   ├── DTOs/
│   ├── Entities/
│   └── Request/
├── Services/
│   ├── Implementations/
│   └── Interfaces/
├── Utils/                       # DateTimeHelper
├── Validations/                 # FluentValidation validators
├── Program.cs
├── appsettings.json             # Plantilla base (se sube al repo)
└── appsettings.Development.json # Valores locales (gitignored)

Siona.Auth.Test/
├── Tests/
│   ├── Extensions/              # Tests de ClaimsPrincipalExtensions
│   ├── UnitTests/               # Tests de AuthService
│   └── IntegrationTests/        # Tests E2E con WebApplicationFactory
```

---

## Instalación y Configuración

### Prerrequisitos

-   .NET SDK 10.0 o superior
-   SQL Server
-   Aplicación registrada en Azure Active Directory (TenantId, ClientId, Audience/Scope)

### 1. Clonar el repositorio

```
git clone <url-del-repositorio>
cd Siona.Auth
```

### 2. Restaurar paquetes

```
dotnet restore
```

### 3. Configurar la aplicación

El proyecto utiliza dos archivos de configuración:

| Archivo | Propósito | ¿Se sube al repo? |
|---|---|---|
| `appsettings.json` | Plantilla base con estructura y valores vacíos | ✅ Sí |
| `appsettings.Development.json` | Valores reales del entorno local | 🔒 No (gitignored) |

Copia `appsettings.json` como `appsettings.Development.json` y completa los valores:

-   `ConnectionStrings:DefaultConnection`
-   `AzureAd:TenantId`, `ClientId`, `Domain`, `Audience`
-   `AuditService:BaseUrl`
-   `Cors:AllowedOrigins`
-   Serilog (niveles y sinks)

### 4. Migraciones y base de datos

```shell
dotnet ef database update
```

### 5. Ejecutar la aplicación

```shell
dotnet run
```

Swagger: https://localhost:{puerto}/swagger/index.html

---

## Operación

### Entornos

-   ASPNETCORE_ENVIRONMENT: Development, Staging, Production
-   Configuración por entorno: appsettings.Development.json, appsettings.Staging.json, appsettings.Production.json

### Seguridad

-   Autenticación mediante JWT Bearer emitidos por Azure AD
-   Autorización basada en claims, roles y/o scopes
-   CORS configurable por entorno

### Observabilidad

-   Serilog con niveles, enriquecedores y sinks configurables
-   Salida a archivo en carpeta Logs/ o a sinks externos (según configuración)

---

## Pruebas

```
dotnet test
```

### Cobertura de tests (31 tests)

| Suite | Tests | Tipo |
|---|---|---|
| `ClaimsPrincipalExtensionsTests` | 13 | Unitarios |
| `AuthServiceTests` | 10 | Unitarios |
| `AuthControllerIntegrationTests` | 8 | Integración |

Los tests de integración utilizan `WebApplicationFactory` con base de datos InMemory y autenticación simulada, sin dependencias externas.

---

## Solución de Problemas

-   Error de conexión a base de datos: validar ConnectionStrings y disponibilidad de SQL Server
-   Respuestas 401 o token inválido: revisar TenantId, Audience/Authority en la configuración de AzureAd y sincronización del reloj del sistema
-   Migraciones: verificar compatibilidad de EF Core y aplicar `dotnet ef database update`
-   CORS: ajustar orígenes permitidos según el entorno

---

## Estado del Proyecto

-   Estado: En desarrollo activo
-   Última versión: 2.2.0 - 19/05/2026
-   Compatibilidad: Development estable; Production requiere configuración de AAD y base de datos
-   Próximos hitos: fortalecimiento de seguridad, auditoría extendida, mejoras de observabilidad y CI/CD

### Política de Versionado Semántico (SemVer 2.0.0)

Este proyecto adopta Versionado Semántico 2.0.0 con el formato MAYOR.MENOR.PARCHE:

-   MAYOR: cambios incompatibles con versiones anteriores.
-   MENOR: nuevas funcionalidades compatibles con versiones anteriores.
-   PARCHE: correcciones compatibles con versiones anteriores.

---

## Contribución

### Estándares de Código

-   Convenciones de .NET y C#
-   Validaciones con FluentValidation (inyectadas en controllers)
-   Mapeo centralizado con Mapster
-   Manejo de excepciones mediante `GlobalExceptionMiddleware` (ProblemDetails)
-   Constantes en lugar de strings mágicos

### Workflow de Desarrollo

-   Crear rama: `git checkout -b feature/nueva-funcionalidad`
-   Implementar siguiendo el patrón de servicios, repositorios, DTOs y validaciones
-   Agregar o actualizar pruebas unitarias
-   Ejecutar `dotnet test`
-   Crear Pull Request con descripción técnica

---

## Documentación Técnica

-   API pública: Swagger/OpenAPI en la ruta `/swagger`
-   Seguridad: autenticación JWT Bearer (Azure AD) con autorización por roles/claims/scopes
-   Estructura y contratos definidos en Controllers, DTOs y Validations

---

## Licencia

Proyecto privado y propietario. Todos los derechos reservados.

---

## Soporte

-   Documentación: Swagger / OpenAPI
-   Contacto técnico: equipo responsable del microservicio Siona.Auth
