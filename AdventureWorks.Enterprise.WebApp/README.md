# AdventureWorks Enterprise - WebApp (Blazor Server)

![Blazor](https://img.shields.io/badge/Blazor-Server-purple)
![.NET 8](https://img.shields.io/badge/.NET-8-blue)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5-purple)

## ?? Descripción

**AdventureWorks.Enterprise.WebApp** es la aplicación frontend desarrollada con **Blazor Server** que proporciona una interfaz de usuario moderna, responsiva e interactiva para el sistema de gestión empresarial AdventureWorks.

## ??? Arquitectura del Frontend

### Patrón de Arquitectura
- **Blazor Server-Side**: Renderizado en servidor con conexión SignalR
- **Component-Based**: Componentes reutilizables y modulares
- **Service Layer**: Servicios para comunicación con API
- **Model Layer**: DTOs para transferencia de datos

### Estructura del Proyecto
```
AdventureWorks.Enterprise.WebApp/
??? ?? Components/              # Componentes compartidos
??? ?? Models/                  # DTOs y modelos de datos
??? ?? Pages/                   # Páginas de la aplicación
??? ?? Services/                # Servicios para consumir API
??? ?? Shared/                  # Layout y componentes globales
??? ?? wwwroot/                 # Archivos estáticos
??? ?? App.razor               # Configuración de rutas
??? ?? Program.cs              # Configuración de la aplicación
??? ?? _Imports.razor          # Importaciones globales
```

## ?? Características de la Interfaz

### ?? Diseño Responsivo
- **Bootstrap 5**: Framework CSS moderno
- **Mobile-First**: Optimizado para dispositivos móviles
- **Adaptive Layout**: Se adapta a diferentes tamaños de pantalla
- **Iconografía**: Open Iconic icons consistentes

### ?? Interactividad
- **Real-time Updates**: Actualizaciones en tiempo real
- **Progressive Enhancement**: Funcionalidad mejorada progresivamente
- **Client-Side Validation**: Validación inmediata en formularios
- **Toast Notifications**: Sistema de notificaciones no intrusivo

### ?? UX/UI Features
- **Navegación intuitiva**: Menú lateral colapsible
- **Breadcrumbs**: Navegación contextual
- **Loading States**: Spinners y estados de carga
- **Error Handling**: Manejo elegante de errores
- **Confirmation Dialogs**: Diálogos de confirmación para acciones críticas

## ?? Páginas Implementadas

### ?? Dashboard Principal (`/`)
- **Resumen ejecutivo** del sistema
- **Métricas clave** de cada módulo
- **Accesos rápidos** a funcionalidades principales
- **Gráficos de estado** del negocio

### ?? Human Resources

#### Empleados (`/employees`)
**Funcionalidades:**
- ? Lista paginada de empleados
- ? Búsqueda por nombre, email o departamento
- ? Formulario de creación/edición
- ? Vista detallada con historial de departamentos
- ? Filtros por departamento y estado activo

**Campos gestionados:**
- Información personal (nombre, email, teléfono)
- Datos laborales (puesto, departamento, fecha de contratación)
- Detalles de contacto y demografía

#### Departamentos (`/departments`)
**Funcionalidades:**
- ? Lista completa de departamentos
- ? Creación y edición de departamentos
- ? Estadísticas por departamento
- ? Gestión de grupos departamentales

### ?? Sales (Ventas)

#### Clientes (`/customers`)
**Funcionalidades:**
- ? Gestión completa de clientes
- ? Búsqueda por nombre y número de cuenta
- ? Información de contacto y territorio
- ? Estadísticas de ventas por cliente

#### Órdenes de Venta (`/salesorders`)
**Funcionalidades:**
- ? Lista de órdenes con paginación
- ? **Búsqueda inteligente de clientes** (reemplaza CustomerId)
- ? **Gestión de detalles** de productos en órdenes
- ? **Vista expandida** automática al hacer click en "Ver"
- ? Formularios de creación con detalles múltiples
- ? Cálculo automático de subtotales y totales

**Características destacadas:**
- ?? **Customer Search**: Búsqueda de clientes por nombre
- ?? **Order Details Management**: Agregar/quitar productos dinámicamente
- ?? **Real-time Calculations**: Cálculos automáticos de precios
- ??? **Auto-expand Details**: Vista automática de detalles sin checkbox

### ?? Production (Producción)

#### Productos (`/products`)
**Funcionalidades:**
- ? Catálogo completo de productos
- ? Búsqueda por nombre y categoría
- ? Gestión de precios e inventario
- ? Control de stock y niveles de seguridad

#### Órdenes de Trabajo (`/workorders`)
**Funcionalidades:**
- ? Gestión de órdenes de producción
- ? Seguimiento de estado de órdenes
- ? Filtros por estado y fecha
- ? Control de cantidades y fechas de vencimiento

### ?? Reports (Reportes) (`/reports`)
**Reportería Avanzada:**
- ?? **HR Reports**: Empleados con más antigüedad por departamento
- ?? **Sales Reports**: Top 10 productos más vendidos
- ?? **Production Reports**: Productos con bajo inventario
- ?? **Territory Performance**: Rendimiento por territorio

## ??? Servicios Implementados

### ?? HTTP Services
Todos los servicios implementan el patrón Repository para consumir la API:

#### IEmployeesService
```csharp
Task<(IEnumerable<EmployeeDto> Items, int Total)> GetAsync(int page, int pageSize, string? search = null);
Task<EmployeeDto?> GetByIdAsync(int id);
Task<EmployeeDto?> CreateAsync(EmployeeCreateDto employee);
Task<bool> UpdateAsync(int id, EmployeeUpdateDto employee);
Task<bool> DeleteAsync(int id);
Task<IEnumerable<EmployeeDto>> SearchAsync(string searchTerm);
```

#### ISalesOrdersService
```csharp
Task<(IEnumerable<SalesOrderCompositeDto> Items, int Total)> GetAsync(int page, int pageSize, bool includeDetails = false);
Task<SalesOrderCompositeDto?> GetByIdAsync(int id);
Task<SalesOrderHeaderDto?> CreateAsync(SalesOrderHeaderDto header);
Task<SalesOrderCompositeDto?> CreateWithDetailsAsync(SalesOrderCompositeCreateDto order);
Task<bool> UpdateAsync(int id, SalesOrderHeaderDto header);
Task<bool> DeleteAsync(int id);
Task<IEnumerable<CustomerBasicDto>> SearchCustomersAsync(string term, CancellationToken token = default);
```

#### IToastService
```csharp
void Success(string message);
void Info(string message);
void Warning(string message);
void Error(string message);
```

### ?? HTTP Client Configuration
```csharp
// Configuración automática de API Key
services.AddHttpClient("Api", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiSettings:BaseUrl"]!);
    client.DefaultRequestHeaders.Add("X-API-Key", builder.Configuration["ApiSettings:ApiKey"]);
});
```

## ?? Componentes Reutilizables

### ?? ConfirmationDialog
**Propósito**: Diálogo modal para confirmación de acciones críticas
**Uso**: Eliminación de registros, acciones irreversibles

```html
<ConfirmationDialog @ref="_confirmDialog" 
                    Title="Eliminar" 
                    Message="¿Confirma eliminar el registro seleccionado?" 
                    OnConfirm="Delete" />
```

### ?? Toasts
**Propósito**: Sistema de notificaciones no intrusivo
**Tipos**: Success, Info, Warning, Error

```html
<Toasts @ref="_toasts" />
```

### ?? Loading States
**Propósito**: Indicadores de carga para mejorar UX
**Implementación**: Spinners de Bootstrap con estado condicional

```html
@if (_loading)
{
    <div class="text-center">
        <span class="spinner-border" role="status"></span>
        <span class="ms-2">Cargando...</span>
    </div>
}
```

## ?? Configuración

### ?? appsettings.json
```json
{
  "ApiSettings": {
    "BaseUrl": "https://localhost:5001/api/",
    "ApiKey": "AdventureWorks-API-Key-DEV-2025"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### ?? Program.cs Highlights
```csharp
// Blazor Server configuration
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// HTTP Clients with API Key
builder.Services.AddHttpClient("Api", client => {
    client.BaseAddress = new Uri(builder.Configuration["ApiSettings:BaseUrl"]!);
    client.DefaultRequestHeaders.Add("X-API-Key", builder.Configuration["ApiSettings:ApiKey"]);
});

// Services registration
builder.Services.AddScoped<IEmployeesService, EmployeesService>();
builder.Services.AddScoped<ISalesOrdersService, SalesOrdersService>();
builder.Services.AddScoped<IToastService, ToastService>();
```

## ?? Temas y Estilos

### ?? Color Scheme
- **Primary**: `#0d6efd` (Bootstrap Blue)
- **Success**: `#198754` (Bootstrap Green)
- **Warning**: `#ffc107` (Bootstrap Yellow)
- **Danger**: `#dc3545` (Bootstrap Red)
- **Info**: `#0dcaf0` (Bootstrap Cyan)

### ?? Responsive Breakpoints
- **xs**: < 576px (Extra small devices)
- **sm**: ? 576px (Small devices)
- **md**: ? 768px (Medium devices)
- **lg**: ? 992px (Large devices)
- **xl**: ? 1200px (Extra large devices)

## ?? Estado y Ciclo de Vida

### Component Lifecycle
```csharp
protected override async Task OnInitializedAsync()
{
    await LoadData();
}

protected override void OnParametersSet()
{
    // Responder a cambios de parámetros
}

public void Dispose()
{
    // Limpieza de recursos
}
```

### State Management
- **Local State**: Variables privadas en componentes
- **Shared State**: Servicios Scoped para compartir datos
- **Real-time Updates**: StateHasChanged() para actualizaciones inmediatas

## ?? Ejecución y Desarrollo

### Desarrollo Local
```bash
cd AdventureWorks.Enterprise.WebApp
dotnet watch run
```

### Build para Producción
```bash
dotnet publish -c Release -o ./publish
```

### Hot Reload
El proyecto está configurado con hot reload para desarrollo:
- Cambios en archivos .razor se reflejan automáticamente
- Cambios en archivos .cs requieren recompilación

## ?? Testing Frontend

### Pruebas de Componentes
```csharp
// Ejemplo de prueba de componente
[Fact]
public void EmployeeList_ShouldRenderCorrectly()
{
    using var ctx = new TestContext();
    var component = ctx.RenderComponent<EmployeeList>();
    
    Assert.NotNull(component.Find("table"));
    Assert.Contains("Empleados", component.Markup);
}
```

### Pruebas de Servicios
```csharp
[Fact]
public async Task EmployeesService_GetAsync_ShouldReturnEmployees()
{
    // Arrange
    var mockHttpClient = new Mock<HttpClient>();
    var service = new EmployeesService(mockHttpClient.Object);
    
    // Act
    var result = await service.GetAsync(1, 10);
    
    // Assert
    Assert.NotNull(result.Items);
}
```

## ?? Performance

### Optimizaciones Implementadas
- **Lazy Loading**: Carga diferida de componentes
- **Virtualization**: Para listas grandes (pendiente)
- **Debouncing**: En búsquedas (350ms)
- **Caching**: Respuestas de API en HttpClient
- **Prerendering**: Para mejorar carga inicial

### Métricas Objetivo
- **First Paint**: < 1.5s
- **Time to Interactive**: < 3s
- **Bundle Size**: < 2MB
- **Memory Usage**: < 50MB

## ?? Seguridad Frontend

### Validación de Entrada
```csharp
[Required(ErrorMessage = "El nombre es requerido")]
[StringLength(50, ErrorMessage = "Máximo 50 caracteres")]
public string Name { get; set; } = string.Empty;
```

### Sanitización
- **HTML Encoding**: Automático en Blazor
- **Input Validation**: DataAnnotations
- **CSRF Protection**: Automático en Blazor Server

### Authentication
- **API Key**: Automática en HttpClient
- **Session Management**: Blazor Server automático

## ?? Roadmap Frontend

### v2.0 Features
- [ ] ?? Progressive Web App (PWA)
- [ ] ?? Real-time notifications con SignalR
- [ ] ?? Charts y gráficos con Chart.js
- [ ] ?? Dark/Light theme toggle
- [ ] ?? Internacionalización (i18n)
- [ ] ?? Mejoras mobile-first
- [ ] ? Accessibility improvements (WCAG 2.1)
- [ ] ?? Búsqueda global unificada

---

**Desarrollado con ?? usando Blazor Server y las mejores prácticas de desarrollo frontend.**