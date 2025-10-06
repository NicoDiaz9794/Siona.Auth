# Siona.Auth

Microservicio de autenticación para la plataforma Siona, desarrollado en .NET 8, con integración a Azure Active Directory (Azure AD) y OAuth 2.0. Este servicio gestiona el registro de usuarios, sesiones activas, cierre de sesión por inactividad y auditoría de acciones y errores.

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
├── Models/
│   ├── Entities/
│   └── DTOs/
├── Data/
│   ├── Context/
│   └── Repositories/
│       ├── Interfaces/
│       └── Implementations/
├── Services/
│   ├── Interfaces/
│   └── Implementations/
├── Mappings/
├── Middleware/
├── Utils/
├── Tests/
│   └── UnitTests/
├── Validations/
├── Program.cs
├── appsettings.json
```

---

## 🚀 Cómo Ejecutar la Aplicación

1. **Clonar el repositorio**
   ```bash
   git clone https://github.com/tu-org/siona.auth.git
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
   - https://localhost:5001/swagger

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

## 📄 Documentación adicional

- CHANGELOG.md
- Seguridad y privacidad
- Auditoría y trazabilidad
