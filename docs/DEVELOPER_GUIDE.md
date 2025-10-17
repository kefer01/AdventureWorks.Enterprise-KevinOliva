# ?? Guía de Desarrollador - AdventureWorks Enterprise

## ?? Introducción

Esta guía proporciona información técnica detallada para desarrolladores que trabajen en el proyecto **AdventureWorks Enterprise**. Cubre arquitectura, patrones de diseño, estándares de código y procedimientos de desarrollo.

## ??? Arquitectura del Sistema

### Patrón Arquitectural
El sistema implementa una **arquitectura de 3 capas** con separación clara de responsabilidades:

```
???????????????????????????????????????
?           Presentation Layer        ?  ? Blazor Server App
???????????????????????????????????????
?            Business Layer           ?  ? Web API Controllers
???????????????????????????????????????
?            Data Layer               ?  ? Entity Framework Core
???????????????????????????????????????
```

### Tecnologías Core
- **.NET 8**: Framework base
- **Blazor Server**: Frontend interactivo
- **Entity Framework Core**: ORM
- **SQL Server**: Base de datos
- **Swagger/OpenAPI**: Documentación API

## ?? API Layer (Backend)

### Estructura de Controllers

#### BaseController Pattern
```csharp
public abstract class BaseController : ControllerBase
{
    protected readonly ILogger Logger;
    
    protected BaseController(ILogger logger)
    {
        Logger = logger;
    }
    
    protected void AddPaginationHeaders(int page, int pageSize, int total)
    {
        Response.Headers.Add("X-Total-Count", total.ToString());
        Response.Headers.Add("X-Page", page.ToString());
        Response.Headers.Add("X-Page-Size", pageSize.ToString());
    }
}
```

#### Controller Implementation Example
```csharp
[ApiController]
[Route("api/[controller]")]
public class EmployeesController : BaseController
{
    private readonly AdventureWorksDbContext _context;
    
    public EmployeesController(AdventureWorksDbContext context, ILogger<EmployeesController> logger) 
        : base(logger)
    {
        _context = context;
    }
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetAll(
        [FromQuery] int page = 1, 
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        // Implementation with pagination and search
    }
}
```

### Entity Framework Core

#### DbContext Configuration
```csharp
public class AdventureWorksDbContext : DbContext
{
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Customer> Customers { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Entity configurations
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.BusinessEntityId);
            entity.Property(e => e.NationalIdNumber).IsRequired().HasMaxLength(15);
            entity.HasOne(e => e.Person).WithOne().HasForeignKey<Employee>(e => e.BusinessEntityId);
        });
    }
}
```

#### Repository Pattern Implementation
```csharp
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
}

public class Repository<T> : IRepository<T> where T : class
{
    private readonly AdventureWorksDbContext _context;
    private readonly DbSet<T> _dbSet;
    
    public Repository(AdventureWorksDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }
    
    // Implementation...
}
```

### DTO Pattern

#### Data Transfer Objects
```csharp
// Input DTO for creation
public class EmployeeCreateDto
{
    [Required]
    [StringLength(15)]
    public string NationalIdNumber { get; set; } = string.Empty;
    
    [Required]
    [StringLength(256)]
    public string LoginId { get; set; } = string.Empty;
    
    [Required]
    [StringLength(50)]
    public string JobTitle { get; set; } = string.Empty;
    
    public DateTime BirthDate { get; set; }
    public DateTime HireDate { get; set; }
}

// Output DTO for responses
public class EmployeeDto
{
    public int BusinessEntityId { get; set; }
    public string NationalIdNumber { get; set; } = string.Empty;
    public string LoginId { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public DateTime HireDate { get; set; }
    public bool CurrentFlag { get; set; }
}
```

#### Mapping Extensions
```csharp
public static class EmployeeExtensions
{
    public static EmployeeDto ToDto(this Employee employee)
    {
        return new EmployeeDto
        {
            BusinessEntityId = employee.BusinessEntityId,
            NationalIdNumber = employee.NationalIdNumber,
            LoginId = employee.LoginId,
            JobTitle = employee.JobTitle,
            BirthDate = employee.BirthDate,
            HireDate = employee.HireDate,
            CurrentFlag = employee.CurrentFlag
        };
    }
    
    public static Employee ToEntity(this EmployeeCreateDto dto)
    {
        return new Employee
        {
            NationalIdNumber = dto.NationalIdNumber,
            LoginId = dto.LoginId,
            JobTitle = dto.JobTitle,
            BirthDate = dto.BirthDate,
            HireDate = dto.HireDate,
            RowGuid = Guid.NewGuid(),
            ModifiedDate = DateTime.UtcNow
        };
    }
}
```

### API Security

#### API Key Middleware
```csharp
public class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ApiKeyMiddleware> _logger;

    public ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration, ILogger<ApiKeyMiddleware> logger)
    {
        _next = next;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (ShouldSkipValidation(context.Request.Path))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue("X-API-Key", out var extractedApiKey))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("API Key was not provided");
            return;
        }

        var apiKey = _configuration.GetValue<string>("ApiKey");
        if (!apiKey.Equals(extractedApiKey))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Unauthorized client");
            return;
        }

        await _next(context);
    }
}
```

## ?? Frontend Layer (Blazor)

### Component Architecture

#### Base Component Pattern
```csharp
public abstract class BaseComponent : ComponentBase, IDisposable
{
    [Inject] protected IToastService ToastService { get; set; } = default!;
    [Inject] protected ILogger<BaseComponent> Logger { get; set; } = default!;
    
    protected bool Loading { get; set; }
    protected string? ErrorMessage { get; set; }
    
    protected async Task ExecuteWithErrorHandling(Func<Task> action)
    {
        try
        {
            Loading = true;
            ErrorMessage = null;
            await action();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error in component operation");
            ErrorMessage = ex.Message;
            ToastService.Error("Ha ocurrido un error: " + ex.Message);
        }
        finally
        {
            Loading = false;
            StateHasChanged();
        }
    }
    
    public virtual void Dispose() { }
}
```

#### Service Injection Pattern
```csharp
@inherits BaseComponent
@inject IEmployeesService EmployeesService

<h3>Empleados</h3>

@if (Loading)
{
    <div class="spinner-border" role="status">
        <span class="visually-hidden">Cargando...</span>
    </div>
}
else if (!string.IsNullOrEmpty(ErrorMessage))
{
    <div class="alert alert-danger">@ErrorMessage</div>
}
else
{
    <!-- Content -->
}

@code {
    private List<EmployeeDto>? employees;
    
    protected override async Task OnInitializedAsync()
    {
        await ExecuteWithErrorHandling(async () =>
        {
            var result = await EmployeesService.GetAllAsync();
            employees = result.ToList();
        });
    }
}
```

### Service Layer Pattern

#### HTTP Service Implementation
```csharp
public interface IEmployeesService
{
    Task<(IEnumerable<EmployeeDto> Items, int Total)> GetAsync(int page, int pageSize, string? search = null);
    Task<EmployeeDto?> GetByIdAsync(int id);
    Task<EmployeeDto?> CreateAsync(EmployeeCreateDto employee);
    Task<bool> UpdateAsync(int id, EmployeeUpdateDto employee);
    Task<bool> DeleteAsync(int id);
}

public class EmployeesService : IEmployeesService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<EmployeesService> _logger;

    public EmployeesService(IHttpClientFactory httpClientFactory, ILogger<EmployeesService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<(IEnumerable<EmployeeDto> Items, int Total)> GetAsync(int page, int pageSize, string? search = null)
    {
        var client = _httpClientFactory.CreateClient("Api");
        var queryParams = $"?page={page}&pageSize={pageSize}";
        
        if (!string.IsNullOrEmpty(search))
            queryParams += $"&search={Uri.EscapeDataString(search)}";

        var response = await client.GetAsync($"employees{queryParams}");
        
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("Failed to get employees. Status: {StatusCode}", response.StatusCode);
            return (Enumerable.Empty<EmployeeDto>(), 0);
        }

        // Extract pagination headers
        var totalHeader = response.Headers.GetValues("X-Total-Count").FirstOrDefault();
        var total = int.TryParse(totalHeader, out var t) ? t : 0;

        var employees = await response.Content.ReadFromJsonAsync<List<EmployeeDto>>() ?? new List<EmployeeDto>();
        return (employees, total);
    }
}
```

### Component Communication

#### Parent-Child Parameter Binding
```csharp
// Child Component
@code {
    [Parameter] public EmployeeDto? Employee { get; set; }
    [Parameter] public EventCallback<EmployeeDto> OnEmployeeSelected { get; set; }
    
    private async Task SelectEmployee(EmployeeDto employee)
    {
        await OnEmployeeSelected.InvokeAsync(employee);
    }
}

// Parent Component
<EmployeeCard Employee="selectedEmployee" 
              OnEmployeeSelected="HandleEmployeeSelection" />

@code {
    private EmployeeDto? selectedEmployee;
    
    private void HandleEmployeeSelection(EmployeeDto employee)
    {
        selectedEmployee = employee;
        StateHasChanged();
    }
}
```

#### State Container Pattern
```csharp
public class AppState
{
    public event Action? OnChange;
    
    private EmployeeDto? _currentEmployee;
    public EmployeeDto? CurrentEmployee
    {
        get => _currentEmployee;
        set
        {
            _currentEmployee = value;
            NotifyStateChanged();
        }
    }
    
    private void NotifyStateChanged() => OnChange?.Invoke();
}

// In component
@implements IDisposable
@inject AppState AppState

@code {
    protected override void OnInitialized()
    {
        AppState.OnChange += StateHasChanged;
    }
    
    public void Dispose()
    {
        AppState.OnChange -= StateHasChanged;
    }
}
```

## ??? Database Design

### Entity Relationships
```sql
-- Core relationships implemented
Employee -> Person (1:1)
Employee -> EmployeeDepartmentHistory (1:N)
Department -> EmployeeDepartmentHistory (1:N)
Customer -> Person (1:1)
SalesOrderHeader -> Customer (N:1)
SalesOrderHeader -> SalesOrderDetail (1:N)
Product -> SalesOrderDetail (1:N)
WorkOrder -> Product (N:1)
```

### Stored Procedures

#### Example: Top Selling Products
```sql
CREATE PROCEDURE usp_GetTopSellingProducts
    @TopN INT = 10
AS
BEGIN
    SELECT TOP (@TopN)
        p.ProductID,
        p.Name,
        SUM(sod.OrderQty) as TotalQuantitySold,
        SUM(sod.LineTotal) as TotalRevenue
    FROM Product p
    INNER JOIN SalesOrderDetail sod ON p.ProductID = sod.ProductID
    INNER JOIN SalesOrderHeader soh ON sod.SalesOrderID = soh.SalesOrderID
    WHERE soh.Status = 5 -- Shipped
    GROUP BY p.ProductID, p.Name
    ORDER BY TotalQuantitySold DESC, TotalRevenue DESC
END
```

## ?? Testing Strategy

### Unit Testing Pattern
```csharp
[Fact]
public async Task GetById_WithValidId_ReturnsEmployee()
{
    // Arrange
    var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
        .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
        .Options;
    
    await using var context = new AdventureWorksDbContext(options);
    var controller = new EmployeesController(context, Mock.Of<ILogger<EmployeesController>>());
    
    var employee = new Employee { BusinessEntityId = 1, JobTitle = "Developer" };
    context.Employees.Add(employee);
    await context.SaveChangesAsync();
    
    // Act
    var result = await controller.GetById(1);
    
    // Assert
    var okResult = Assert.IsType<OkObjectResult>(result.Result);
    var returnedEmployee = Assert.IsType<EmployeeDto>(okResult.Value);
    Assert.Equal("Developer", returnedEmployee.JobTitle);
}
```

### Integration Testing
```csharp
public class ApiIntegrationTest : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public ApiIntegrationTest(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
        _client.DefaultRequestHeaders.Add("X-API-Key", "test-api-key");
    }

    [Fact]
    public async Task GetEmployees_ReturnsSuccessAndCorrectContentType()
    {
        // Act
        var response = await _client.GetAsync("/api/employees");

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal("application/json; charset=utf-8", response.Content.Headers.ContentType?.ToString());
    }
}
```

## ?? Development Workflow

### Git Workflow
```bash
# Feature development
git checkout develop
git pull origin develop
git checkout -b feature/employee-search
# ... develop feature ...
git add .
git commit -m "feat: add employee search functionality"
git push origin feature/employee-search
# Create PR to develop

# Release workflow
git checkout develop
git pull origin develop
git checkout -b release/v1.2.0
# ... final testing and bug fixes ...
git checkout main
git merge release/v1.2.0
git tag v1.2.0
git push origin main --tags
```

### Code Review Checklist
- [ ] **Functionality**: Does it work as expected?
- [ ] **Tests**: Are there appropriate unit/integration tests?
- [ ] **Performance**: Any performance concerns?
- [ ] **Security**: Input validation and authorization?
- [ ] **Code Style**: Follows established conventions?
- [ ] **Documentation**: Is code self-documenting with comments where needed?

## ?? Performance Guidelines

### API Performance
- **Response Times**: < 200ms for simple queries, < 500ms for complex
- **Pagination**: Always implement for list endpoints
- **Caching**: Use HTTP caching headers appropriately
- **Query Optimization**: Use Entity Framework efficiently

### Frontend Performance
- **Bundle Size**: Monitor JavaScript bundle size
- **Lazy Loading**: Implement for large components
- **State Management**: Minimize unnecessary re-renders
- **Memory Management**: Dispose of subscriptions and timers

## ?? Security Guidelines

### Input Validation
```csharp
[HttpPost]
public async Task<ActionResult<EmployeeDto>> Create([FromBody] EmployeeCreateDto dto)
{
    if (!ModelState.IsValid)
        return BadRequest(ModelState);
    
    // Additional business validation
    if (await _context.Employees.AnyAsync(e => e.NationalIdNumber == dto.NationalIdNumber))
        return BadRequest("National ID already exists");
    
    // Process...
}
```

### Data Protection
- **Sensitive Data**: Never log sensitive information
- **Connection Strings**: Use secure configuration
- **API Keys**: Store in secure configuration/key vault
- **Personal Data**: Implement data protection regulations compliance

## ?? Deployment

### Environment Configuration
```json
// appsettings.Production.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=prod-server;Database=AdventureWorks;Trusted_Connection=false;User Id=app_user;Password=***;"
  },
  "ApiKey": "AdventureWorks-API-Key-2025-Enterprise",
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### Docker Configuration
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["AdventureWorks.Enterprise.Api/AdventureWorks.Enterprise.Api.csproj", "AdventureWorks.Enterprise.Api/"]
RUN dotnet restore "AdventureWorks.Enterprise.Api/AdventureWorks.Enterprise.Api.csproj"
COPY . .
WORKDIR "/src/AdventureWorks.Enterprise.Api"
RUN dotnet build "AdventureWorks.Enterprise.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AdventureWorks.Enterprise.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AdventureWorks.Enterprise.Api.dll"]
```

## ?? Documentation Standards

### XML Documentation
```csharp
/// <summary>
/// Retrieves a paginated list of employees with optional search functionality
/// </summary>
/// <param name="page">Page number (1-based)</param>
/// <param name="pageSize">Number of items per page (max 100)</param>
/// <param name="search">Optional search term for filtering employees</param>
/// <returns>Paginated list of employees with total count in headers</returns>
/// <response code="200">Returns the list of employees</response>
/// <response code="400">If the pagination parameters are invalid</response>
[HttpGet]
[ProducesResponseType(typeof(IEnumerable<EmployeeDto>), 200)]
[ProducesResponseType(400)]
public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetAll(
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10,
    [FromQuery] string? search = null)
```

### README Template
```markdown
# Component/Feature Name

## Description
Brief description of what this component/feature does.

## Usage
```csharp
// Code example
```

## Parameters
- `param1`: Description
- `param2`: Description

## Examples
### Basic Usage
### Advanced Usage

## Dependencies
- Dependency 1
- Dependency 2

## Testing
How to test this component/feature.
```

---

**Esta guía debe mantenerse actualizada con los cambios en la arquitectura y nuevas características del sistema.**