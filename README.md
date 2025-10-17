# AdventureWorks Enterprise Solution

![.NET](https://img.shields.io/badge/.NET-8.0-blue)
![Blazor](https://img.shields.io/badge/Blazor-WebAssembly-purple)
![SQL Server](https://img.shields.io/badge/SQL%20Server-2019+-red)
![License](https://img.shields.io/badge/License-MIT-green)

Sistema empresarial completo desarrollado con .NET 8, Blazor Server y SQL Server, basado en la base de datos AdventureWorks2014. Incluye módulos de Recursos Humanos, Ventas y Producción con APIs REST completas y interfaz web moderna.

## ??? Arquitectura de la Solución

```
AdventureWorks.Enterprise/
??? ?? AdventureWorks.Enterprise.Api/          # API REST (.NET 8)
??? ?? AdventureWorks.Enterprise.WebApp/       # Frontend Blazor Server
??? ?? AdventureWorks.Enterprise.Api.Tests/    # Pruebas Unitarias e Integración
??? ?? docs/                                   # Documentación
```

## ? Características Principales

### ?? API REST (AdventureWorks.Enterprise.Api)
- **Arquitectura Clean Architecture** con separación de responsabilidades
- **Autenticación por API Key** (X-API-Key header)
- **Operaciones CRUD completas** para todos los módulos
- **Paginación automática** en todas las consultas
- **Búsquedas avanzadas** y filtros
- **Stored Procedures** optimizados para reportería
- **Swagger/OpenAPI** para documentación automática
- **Logging estructurado** con Microsoft.Extensions.Logging
- **Middleware personalizado** para autenticación y manejo de errores

### ?? Frontend Blazor Server (AdventureWorks.Enterprise.WebApp)
- **Blazor Server** con .NET 8
- **Bootstrap 5** para UI/UX responsivo
- **Componentes reutilizables** para formularios y tablas
- **Paginación automática** en todas las vistas
- **Gestión de estado** reactivo
- **Manejo de errores** centralizado
- **Interfaz intuitiva** para los tres módulos

### ?? Suite de Pruebas Completa
- **127+ pruebas unitarias** con xUnit
- **Pruebas de integración** end-to-end
- **Pruebas de rendimiento** con datasets grandes
- **Pruebas de seguridad** y validación
- **Cobertura > 85%** de código crítico
- **Mocking con Moq** y **FluentAssertions**

## ?? Módulos Funcionales

### ?? Human Resources (RRHH)
- ? Gestión de empleados y departamentos
- ? Historial de departamentos por empleado
- ? Búsquedas por cargo, departamento, estado
- ? Reportes de antigüedad y permanencia

### ?? Sales (Ventas)
- ? Gestión de clientes y órdenes de venta
- ? Estadísticas de ventas por cliente
- ? Top 10 productos más vendidos
- ? Análisis de rendimiento por territorio

### ?? Production (Producción)
- ? Catálogo de productos y subcategorías
- ? Gestión de inventario por ubicación
- ? Control de stock y reorden
- ? Reportes de productos con bajo inventario
- ? Órdenes de trabajo y manufactura

## ?? Inicio Rápido

### Prerrequisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server 2019+](https://www.microsoft.com/sql-server/) o SQL Server LocalDB
- [Visual Studio 2022](https://visualstudio.microsoft.com/) o [VS Code](https://code.visualstudio.com/)
- [Git](https://git-scm.com/)

### Instalación

1. **Clonar el repositorio**
```bash
git clone https://github.com/tu-usuario/AdventureWorks.Enterprise.git
cd AdventureWorks.Enterprise
```

2. **Configurar la base de datos**
```bash
# Crear la base de datos AdventureWorks2014
# Ejecutar scripts en este orden:
# 1. AdventureWorks.Enterprise.Api/Github/ContextoBD.sql
# 2. AdventureWorks.Enterprise.Api/Github/ScriptsAdventureWorks.Enterprise.sql
```

3. **Configurar cadenas de conexión**
```bash
# API - appsettings.json
cd AdventureWorks.Enterprise.Api
cp appsettings.json appsettings.Development.json
# Editar la cadena de conexión en appsettings.Development.json

# WebApp - appsettings.json  
cd ../AdventureWorks.Enterprise.WebApp
cp appsettings.json appsettings.Development.json
# Configurar URL de la API
```

4. **Ejecutar la solución**
```bash
# Terminal 1 - API
cd AdventureWorks.Enterprise.Api
dotnet run

# Terminal 2 - WebApp
cd AdventureWorks.Enterprise.WebApp
dotnet run
```

5. **Acceder a las aplicaciones**
- ?? **API**: https://localhost:5001 (Swagger UI disponible)
- ?? **WebApp**: https://localhost:7001

## ?? Configuración de Autenticación

La API utiliza autenticación por API Key. Incluir en todas las requests:

```http
X-API-Key: AdventureWorks-API-Key-DEV-2025
```

**Claves disponibles:**
- **Desarrollo**: `AdventureWorks-API-Key-DEV-2025`
- **Producción**: `AdventureWorks-API-Key-2025-Enterprise`

## ?? Endpoints Principales

### Human Resources
```http
GET    /api/employees              # Listar empleados
GET    /api/employees/{id}         # Obtener empleado
GET    /api/employees/search       # Buscar empleados
GET    /api/employees/active       # Empleados activos
GET    /api/departments            # Listar departamentos
```

### Sales
```http
GET    /api/customers              # Listar clientes
GET    /api/customers/{id}/statistics # Estadísticas cliente
GET    /api/salesorders            # Órdenes de venta
GET    /api/salesorders/by-customer/{id} # Órdenes por cliente
```

### Production
```http
GET    /api/products               # Listar productos
GET    /api/products/search        # Buscar productos
GET    /api/products/active        # Productos activos
GET    /api/products/low-inventory # Bajo inventario
GET    /api/workorders             # Órdenes de trabajo
```

### Reports
```http
GET    /api/reports/hr/longest-tenure-employees    # Top empleados antigüedad
GET    /api/reports/sales/top-selling-products     # Top 10 productos vendidos
GET    /api/reports/production/low-inventory-products # Productos bajo stock
```

## ?? Ejecutar Pruebas

```bash
# Todas las pruebas
dotnet test

# Solo pruebas unitarias
dotnet test --filter "Category=Unit"

# Con cobertura de código
dotnet test --collect:"XPlat Code Coverage"

# Pruebas específicas
dotnet test --filter "FullyQualifiedName~ProductsController"
```

## ?? Documentación

- ?? [Guía del Desarrollador](docs/DEVELOPER_GUIDE.md)
- ?? [Guía de Pruebas](docs/TESTING_GUIDE.md)
- ?? [Guía de Seguridad](docs/SECURITY_GUIDE.md)
- ?? [Guía de Despliegue](docs/DEPLOYMENT_GUIDE.md)
- ?? [Guía del Usuario](docs/USER_GUIDE.md)

## ??? Tecnologías Utilizadas

| Componente | Tecnología | Versión |
|------------|------------|---------|
| **Backend** | .NET | 8.0 |
| **Frontend** | Blazor Server | 8.0 |
| **Base de Datos** | SQL Server | 2019+ |
| **ORM** | Entity Framework Core | 8.0 |
| **Testing** | xUnit + Moq + FluentAssertions | Latest |
| **Documentation** | Swagger/OpenAPI | 3.0 |
| **UI Framework** | Bootstrap | 5.3 |
| **Icons** | Font Awesome | 6.0 |

## ?? Estadísticas del Proyecto

- **Líneas de código**: ~50,000+
- **Controladores API**: 10+
- **Entidades de datos**: 25+
- **Páginas Blazor**: 15+
- **Componentes reutilizables**: 8+
- **Pruebas automatizadas**: 127+
- **Cobertura de código**: 85%+

## ?? Pipeline CI/CD

```yaml
# GitHub Actions workflow incluido
? Build y compilación
? Pruebas unitarias
? Pruebas de integración
? Análisis de código estático
? Generación de reportes de cobertura
? Despliegue automático
```

## ?? Contribución

1. Fork el proyecto
2. Crear una rama feature (`git checkout -b feature/AmazingFeature`)
3. Commit los cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abrir un Pull Request

## ?? Roadmap

- [ ] ?? Integración con Azure AD
- [ ] ?? Dashboard de analytics avanzado
- [ ] ?? Sincronización en tiempo real
- [ ] ?? Aplicación móvil con MAUI
- [ ] ?? Internacionalización (i18n)
- [ ] ?? Métricas y monitoring con Application Insights

## ?? Licencia

Este proyecto está bajo la Licencia MIT - ver el archivo [LICENSE](LICENSE) para detalles.

## ?? Contacto

**Equipo de Desarrollo AdventureWorks Enterprise**
- ?? Email: dev@adventureworks.com
- ?? Website: https://adventureworks.enterprise.com
- ?? Twitter: [@AdventureWorksDev](https://twitter.com/AdventureWorksDev)

---

? **¡Dale una estrella si este proyecto te ayudó!** ?