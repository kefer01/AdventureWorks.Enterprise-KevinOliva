# AdventureWorks Enterprise API

## Descripción
API REST completa para el Sistema de Gestión Empresarial de AdventureWorks, desarrollada con .NET 8 y Entity Framework Core.

## Características

### Módulos Implementados
- **Human Resources (RRHH)**: Gestión de empleados y departamentos
- **Sales (Ventas)**: Gestión de clientes, vendedores y órdenes de venta
- **Production (Producción)**: Gestión de productos, inventario y órdenes de trabajo

### Tecnologías Utilizadas
- **.NET 8**: Framework principal
- **Entity Framework Core**: ORM para acceso a datos
- **SQL Server**: Base de datos AdventureWorks2014
- **Swagger/OpenAPI**: Documentación de la API
- **Middleware de autenticación**: API Key (X-API-Key)

## Configuración

### Requisitos
- .NET 8 SDK
- SQL Server con base de datos AdventureWorks2014
- Visual Studio 2022 o VS Code

### Configuración de la Base de Datos
1. Actualizar la cadena de conexión en `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=AdventureWorks2014;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
  }
}
```

2. Ejecutar los stored procedures del archivo `ScriptsAdventureWorks.Enterprise.sql` en la base de datos.

### API Key
La API está protegida con autenticación por API Key. Incluir el header `X-API-Key` en todas las solicitudes:

**Desarrollo**: `AdventureWorks-API-Key-DEV-2025`
**Producción**: `AdventureWorks-API-Key-2025-Enterprise`

## Endpoints Principales

### Human Resources
- `GET /api/employees` - Listar empleados
- `GET /api/employees/{id}` - Obtener empleado por ID
- `GET /api/employees/search?searchTerm={term}` - Buscar empleados
- `GET /api/employees/active` - Empleados activos
- `GET /api/departments` - Listar departamentos
- `GET /api/departments/{id}/statistics` - Estadísticas de departamento

### Sales
- `GET /api/customers` - Listar clientes
- `GET /api/customers/{id}/statistics` - Estadísticas de cliente
- `GET /api/salesorders` - Listar órdenes de venta
- `GET /api/salesorders/by-customer/{id}` - Órdenes por cliente
- `GET /api/salesorders/by-date-range` - Órdenes por rango de fechas

### Production
- `GET /api/products` - Listar productos
- `GET /api/products/search?searchTerm={term}` - Buscar productos
- `GET /api/products/active` - Productos activos
- `GET /api/products/low-inventory` - Productos con bajo inventario
- `GET /api/productinventory/summary/{id}` - Resumen de inventario
- `GET /api/workorders` - Listar órdenes de trabajo
- `GET /api/workorders/active` - Órdenes de trabajo activas

### Reports (Reportería Avanzada)
- `GET /api/reports/hr/longest-tenure-employees` - Empleados con más antigüedad
- `GET /api/reports/sales/top-selling-products` - Top 10 productos más vendidos
- `GET /api/reports/production/low-inventory-products` - Productos con bajo inventario
- `GET /api/reports/sales/performance-by-territory` - Rendimiento por territorio

## Características de los Controladores

### Funcionalidades CRUD Completas
Todos los controladores incluyen:
- **GET** - Listar con paginación
- **GET {id}** - Obtener por ID
- **POST** - Crear nuevo registro
- **PUT {id}** - Actualizar registro
- **DELETE {id}** - Eliminar registro

### Búsquedas y Filtros
- Búsqueda por términos específicos
- Filtros por entidades relacionadas
- Paginación automática
- Headers de respuesta con información de paginación

### Manejo de Errores
- Logging detallado de operaciones
- Manejo de excepciones con respuestas HTTP apropiadas
- Validación de entrada de datos
- Mensajes de error descriptivos

## Seguridad

### Autenticación
- Middleware de API Key personalizado
- Validación en todos los endpoints (excepto Swagger y health checks)
- Logging de intentos de acceso

### Validaciones
- DataAnnotations en modelos
- Validación de entrada en controladores
- Sanitización de datos

## Desarrollo

### Ejecutar la API
```bash
cd AdventureWorks.Enterprise.Api
dotnet run
```

La API estará disponible en:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `https://localhost:5001/swagger`

### Estructura del Proyecto
```
AdventureWorks.Enterprise.Api/
??? Controllers/
?   ??? Base/
?   ?   ??? BaseController.cs
?   ??? EmployeesController.cs
?   ??? DepartmentsController.cs
?   ??? ProductsController.cs
?   ??? CustomersController.cs
?   ??? SalesOrdersController.cs
?   ??? WorkOrdersController.cs
?   ??? ProductSubcategoriesController.cs
?   ??? ProductInventoryController.cs
?   ??? ReportsController.cs
??? Data/
?   ??? Entities/
?   ?   ??? [Entity Classes]
?   ??? AdventureWorksDbContext.cs
??? Middleware/
?   ??? ApiKeyMiddleware.cs
??? Github/
    ??? ContextoBD.sql
    ??? ScriptsAdventureWorks.Enterprise.sql
    ??? POLITICAS_DESARROLLO.md
```

## Próximos Pasos
1. Integración con el frontend Blazor
2. Implementación de pruebas unitarias
3. Configuración de CI/CD
4. Documentación adicional de endpoints específicos

## Contacto
Para preguntas o problemas, consultar las políticas de desarrollo en `POLITICAS_DESARROLLO.md`.