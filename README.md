# Siona.Auth

Microservicio de autenticación para la plataforma Siona, desarrollado en .NET 8, con integración a Azure Active Directory (Azure AD) y OAuth 2.0. Este servicio gestiona el registro de usuarios, sesiones activas, cierre de sesión por inactividad y se conecta con auditoría para el registro de acciones y errores.

---

## 🚀 Tecnologías

- ASP.NET Core 8
- Azure Active Directory (OAuth 2.0)
- Entity Framework Core (SQL Server)
- AutoMapper
- Serilog
- FluentValidation
- xUnit + Moq
- MSAL.js (en el frontend React)
- Swagger (OpenAPI)

---

## 📁 Estructura del Proyecto

```
/Siona.Auth
├── Controllers/
├── Data/
│   ├── Context/
│   └── Repositories/
│       ├── Interfaces/
│       └── Implementations/
├── Extensions/
├── Logs/
├── Mappings/
├── Middleware/
├── Migrations/
├── Models/
│   ├── Configurations/
│   └── DTOs/
│   └── Enitities/
│   └── Request/
├── Services/
│   ├── Implementations/
│   └── Interfaces/
├── Tests/
│   └── UnitTests/
├── Utils/
├── Validations/
├── Program.cs
├── appsettings.json
```

---

## 🚀 Cómo Ejecutar la Aplicación

1. **Clonar el repositorio**
   ```bash
   git clone https://KPMGAplicacionesColombia@dev.azure.com/KPMGAplicacionesColombia/SIONA/_git/Siona.Auth
   cd siona.auth
   ```

2. **Configurar `appsettings.json`**
   - Agrega tu cadena de conexión de SQL Server.
   - Configura los valores de Azure AD (`TenantId`, `ClientId`, `Audience`, etc.).

3. **Restaurar paquetes**
   ```bash
   dotnet restore
   ```

4. **Ejecutar la aplicación**
   ```bash
   dotnet run
   ```

5. **Acceder a Swagger**
   - https://localhost:7260/swagger/index.html

---

## 🛡️ Seguridad

Este microservicio implementa autenticación basada en tokens JWT emitidos por Azure AD. Las sesiones se auditan y se pueden cerrar automáticamente por inactividad.

---

## 🧪 Pruebas

Las pruebas unitarias están implementadas con `xUnit` y `Moq`. Puedes ejecutarlas con:

```bash
dotnet test
```

---
## 🧱 Migraciones con EF Core
1. Agregar una migración
```bash
dotnet ef migrations add InitialCreate 
```
2. Aplicar migración
```bash
dotnet ef database update
```

---

## 📄 Documentación adicional

- CHANGELOG.md
- Seguridad y privacidad
- Auditoría y trazabilidad
