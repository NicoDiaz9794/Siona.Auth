# Siona.Auth – Sistema de Autenticación y Autorización

## Descripción del Proyecto

Siona.Auth es el microservicio de autenticación y autorización de la plataforma SIONA. Provee inicio de sesión federado con Azure Active Directory (OAuth 2.0 / OpenID Connect), emisión y validación de tokens JWT, administración de sesiones y endpoints protegidos para consumo por otros microservicios y aplicaciones frontend.

---

## Arquitectura del Sistema

### Patrón Arquitectónico

-   API REST con ASP.NET Core 8
-   Inversión de dependencias (DI) nativa de .NET
-   Capas de Controladores, Servicios, Repositorios, DTOs y Validaciones
-   AutoMapper para mapeo entre entidades y DTOs
-   Middleware para manejo centralizado de errores y auditoría

### Stack Tecnológico

-   Backend: ASP.NET Core 8 (Web API)
-   Autenticación: Azure Active Directory (OAuth 2.0 / OIDC) con JWT Bearer
-   Base de datos: SQL Server con Entity Framework Core
-   Documentación: Swagger / OpenAPI
-   Logging: Serilog
-   Validaciones: FluentValidation
-   Pruebas: xUnit + Moq
-   CI/CD: Azure Pipelines (según configuración del repositorio)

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
├── Extensions/                  # Métodos de extensión (DI, Auth, Swagger)
├── Logs/                        # Salida de logs (Serilog)
├── Mappings/                    # Perfiles de AutoMapper
├── Middleware/                  # Auditoría y manejo de errores
├── Migrations/                  # Migraciones EF Core
├── Models/
│   ├── Configurations/
│   ├── DTOs/
│   ├── Entities/
│   └── Request/
├── Services/
│   ├── Implementations/
│   └── Interfaces/
├── Tests/
│   └── UnitTests/
├── Utils/
├── Validations/
├── Program.cs
└── appsettings.json
```

---

## Instalación y Configuración

### Prerrequisitos

-   .NET SDK 8.0 o superior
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

### 3. Configurar la aplicación (appsettings.{Environment}.json o variables de entorno)

-   ConnectionStrings:DefaultConnection
-   AzureAd:TenantId
-   AzureAd:ClientId
-   AzureAd:Audience
-   AzureAd:Instance o Authority
-   Logging (niveles y sinks de Serilog)
-   AllowedHosts y CORS (si aplica)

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

---

## Solución de Problemas

-   Error de conexión a base de datos: validar ConnectionStrings y disponibilidad de SQL Server
-   Respuestas 401 o token inválido: revisar TenantId, Audience/Authority en la configuración de AzureAd y sincronización del reloj del sistema
-   Migraciones: verificar compatibilidad de EF Core y aplicar `dotnet ef database update`
-   CORS: ajustar orígenes permitidos según el entorno

---

## Estado del Proyecto

-   Estado: En desarrollo activo
-   Última versión: 2.1.0 - 11/05/2026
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
-   Validaciones con FluentValidation
-   Perfiles de mapeo centralizados con AutoMapper
-   Manejo de errores y auditoría mediante middleware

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
