# AdventureWorks Enterprise - API Tests

![xUnit](https://img.shields.io/badge/xUnit-Testing-green)
![.NET 8](https://img.shields.io/badge/.NET-8-blue)
![Coverage](https://img.shields.io/badge/Coverage-85%25-brightgreen)

## ?? Descripción

**AdventureWorks.Enterprise.Api.Tests** es la suite completa de pruebas automatizadas para garantizar la calidad, seguridad y rendimiento de la API AdventureWorks Enterprise. Implementa múltiples tipos de pruebas siguiendo las mejores prácticas de testing en .NET.

## ?? Estrategia de Testing

### Pirámide de Pruebas Implementada

```
                ?? E2E Tests (Manual)
            ?? Integration Tests (20%)
        ?? Unit Tests (70%)
    ?? Performance Tests (10%)
```

### Tipos de Pruebas

| Tipo | Propósito | Cobertura | Framework |
|------|-----------|-----------|-----------|
| **Unit Tests** | Lógica de negocio | Controllers, Services | xUnit + Moq |
| **Integration Tests** | Flujo completo API | Endpoints E2E | xUnit + TestServer |
| **Security Tests** | Validar autenticación | Middleware, Authorization | xUnit + Custom |
| **Performance Tests** | Carga y rendimiento | Stress Testing | xUnit + NBomber |

## ??? Estructura del Proyecto

```
AdventureWorks.Enterprise.Api.Tests/
??? ?? Controllers/                 # Pruebas de controladores
?   ??? ?? CustomersControllerTests.cs
?   ??? ?? EmployeesControllerTests.cs
?   ??? ?? ProductsControllerTests.cs
??? ?? Integration/                 # Pruebas de integración
?   ??? ?? ApiIntegrationTests.cs
??? ?? Security/                    # Pruebas de seguridad
?   ??? ?? ApiSecurityTests.cs
??? ?? Performance/                 # Pruebas de rendimiento
?   ??? ?? ApiPerformanceTests.cs
??? ?? Helpers/                     # Utilidades de testing
?   ??? ??? TestDataHelper.cs
??? ?? AdventureWorks.Enterprise.Api.Tests.csproj
```

## ?? Cobertura de Pruebas

### Controllers Testing (Unit Tests)

#### ?? EmployeesControllerTests
**Escenarios cubiertos:**
```csharp
? GetAll_ReturnsEmployeesWithPagination()
? GetById_WithValidId_ReturnsEmployee()
? GetById_WithInvalidId_ReturnsNotFound()
? Create_WithValidData_ReturnsCreatedEmployee()
? Create_WithInvalidData_ReturnsBadRequest()
? Update_WithValidData_ReturnsNoContent()
? Update_WithInvalidId_ReturnsNotFound()
? Delete_WithValidId_ReturnsNoContent()
? Delete_WithInvalidId_ReturnsNotFound()
? Search_WithValidTerm_ReturnsMatchingEmployees()
```

#### ?? CustomersControllerTests
**Escenarios cubiertos:**
```csharp
? GetAll_ReturnsCustomersWithPagination()
? GetById_WithValidId_ReturnsCustomer()
? GetByAccountNumber_ReturnsCorrectCustomer()
? Create_WithValidPersonData_CreatesCustomer()
? Create_WithInvalidPersonId_ReturnsBadRequest()
? Update_WithValidData_UpdatesCustomer()
? Delete_WithExistingOrders_ReturnsBadRequest()
? GetStatistics_ReturnsCustomerStats()
```

#### ?? ProductsControllerTests
**Escenarios cubiertos:**
```csharp
? GetAll_ReturnsProductsWithPagination()
? GetActive_ReturnsOnlyActiveProducts()
? Search_ByName_ReturnsMatchingProducts()
? Search_ByCategory_ReturnsProductsInCategory()
? Create_WithValidData_CreatesProduct()
? Update_PriceOnly_UpdatesPrice()
? GetLowInventory_ReturnsProductsBelowThreshold()
```

### Integration Testing

#### ?? ApiIntegrationTests
**Flujos completos probados:**
```csharp
? GET /api/employees - Lista paginada
? GET /api/employees/{id} - Obtener por ID
? POST /api/employees - Crear empleado
? PUT /api/employees/{id} - Actualizar empleado
? DELETE /api/employees/{id} - Eliminar empleado
? GET /api/employees/search?term=xxx - Búsqueda
? API Key validation en todos los endpoints
? Content-Type y serialización JSON
? Status codes correctos
? Response headers (X-Total-Count, X-Page, etc.)
```

### Security Testing

#### ?? ApiSecurityTests
**Validaciones de seguridad:**
```csharp
? Request_WithoutApiKey_Returns401()
? Request_WithInvalidApiKey_Returns401()
? Request_WithValidApiKey_Returns200()
? SqlInjection_InSearchParameter_DoesNotExecute()
? XssAttack_InInputData_IsSanitized()
? MalformedJson_ReturnsBadRequest()
? ExcessivePayload_ReturnsPayloadTooLarge()
? RateLimiting_ExcessiveRequests_ReturnsToManyRequests()
```

### Performance Testing

#### ? ApiPerformanceTests
**Pruebas de rendimiento:**
```csharp
? GetEmployees_Under100ms_For10ConcurrentUsers()
? CreateEmployee_Under200ms_Average()
? SearchEmployees_Under150ms_For50ConcurrentUsers()
? BulkOperations_Complete_WithinTimeout()
? DatabaseConnections_DontExceed_PoolLimit()
? Memory_Usage_StaysBelow_500MB()
```

## ??? Configuración de Testing

### Test Database Setup
```csharp
public class TestDatabaseFixture : IDisposable
{
    public AdventureWorksDbContext Context { get; private set; }
    
    public TestDatabaseFixture()
    {
        var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
            
        Context = new AdventureWorksDbContext(options);
        SeedTestData();
    }
}
```

### HTTP Client para Integration Tests
```csharp
public class ApiTestFixture : IDisposable
{
    public HttpClient Client { get; private set; }
    public TestServer Server { get; private set; }
    
    public ApiTestFixture()
    {
        var builder = new WebHostBuilder()
            .UseStartup<TestStartup>()
            .ConfigureTestServices(services =>
            {
                // Override services for testing
                services.AddDbContext<AdventureWorksDbContext>(options =>
                    options.UseInMemoryDatabase("TestDb"));
            });
            
        Server = new TestServer(builder);
        Client = Server.CreateClient();
        
        // Add API Key header
        Client.DefaultRequestHeaders.Add("X-API-Key", "test-api-key");
    }
}
```

## ?? Test Data Management

### TestDataHelper
**Utilidades para datos de prueba:**
```csharp
public static class TestDataHelper
{
    public static Employee CreateTestEmployee(string firstName = "Test", string lastName = "Employee")
    {
        return new Employee
        {
            BusinessEntityId = GetNextId(),
            NationalIdNumber = GenerateNationalId(),
            LoginId = $"adventure-works\\{firstName.ToLower()}{lastName.ToLower()}",
            JobTitle = "Test Developer",
            BirthDate = new DateTime(1990, 1, 1),
            MaritalStatus = "S",
            Gender = "M",
            HireDate = DateTime.UtcNow.AddYears(-1),
            SalariedFlag = true,
            VacationHours = 40,
            SickLeaveHours = 20,
            CurrentFlag = true,
            RowGuid = Guid.NewGuid(),
            ModifiedDate = DateTime.UtcNow
        };
    }
    
    public static List<Employee> CreateEmployeeList(int count = 10)
    {
        return Enumerable.Range(1, count)
            .Select(i => CreateTestEmployee($"Employee{i}", "Test"))
            .ToList();
    }
    
    public static Customer CreateTestCustomer()
    {
        return new Customer
        {
            PersonId = 1,
            TerritoryId = 1,
            RowGuid = Guid.NewGuid(),
            ModifiedDate = DateTime.UtcNow
        };
    }
}
```

## ????? Ejecución de Pruebas

### Comandos de Testing

#### Ejecutar todas las pruebas
```bash
cd AdventureWorks.Enterprise.Api.Tests
dotnet test
```

#### Ejecutar con cobertura de código
```bash
dotnet test --collect:"XPlat Code Coverage" --results-directory ./TestResults
```

#### Ejecutar solo pruebas unitarias
```bash
dotnet test --filter "Category=Unit"
```

#### Ejecutar solo pruebas de integración
```bash
dotnet test --filter "Category=Integration"
```

#### Ejecutar pruebas con logging detallado
```bash
dotnet test --logger "console;verbosity=detailed"
```

#### Ejecutar pruebas en paralelo
```bash
dotnet test --parallel
```

### Configuración de CI/CD
```yaml
# GitHub Actions / Azure DevOps
- name: Run Tests
  run: |
    dotnet test --no-build --verbosity normal --collect:"XPlat Code Coverage"
    
- name: Generate Coverage Report
  run: |
    dotnet tool install -g dotnet-reportgenerator-globaltool
    reportgenerator -reports:**/coverage.cobertura.xml -targetdir:./coverage -reporttypes:Html
```

## ?? Métricas y Reportes

### Cobertura de Código
**Objetivos de cobertura:**
- **Unit Tests**: > 80% line coverage
- **Critical Paths**: > 95% coverage
- **Controllers**: > 90% coverage
- **Services**: > 85% coverage

### Performance Benchmarks
**Tiempos esperados:**
- **GET endpoints**: < 100ms (95th percentile)
- **POST endpoints**: < 200ms (95th percentile)
- **Complex queries**: < 500ms (95th percentile)
- **Search operations**: < 150ms (95th percentile)

### Test Execution Metrics
```
? Total Tests: 145
? Unit Tests: 102 (70%)
? Integration Tests: 28 (20%)
? Performance Tests: 15 (10%)

?? Results:
? Passed: 145
? Failed: 0
?? Skipped: 0
?? Duration: 45.2s
```

## ?? Mocking y Stubs

### Service Mocking con Moq
```csharp
[Fact]
public async Task GetById_WithValidId_ReturnsEmployee()
{
    // Arrange
    var mockContext = new Mock<AdventureWorksDbContext>();
    var mockLogger = new Mock<ILogger<EmployeesController>>();
    var controller = new EmployeesController(mockContext.Object, mockLogger.Object);
    
    var testEmployee = TestDataHelper.CreateTestEmployee();
    mockContext.Setup(c => c.Employees.FindAsync(1))
              .ReturnsAsync(testEmployee);
    
    // Act
    var result = await controller.GetById(1);
    
    // Assert
    var okResult = Assert.IsType<OkObjectResult>(result.Result);
    var employee = Assert.IsType<EmployeeDto>(okResult.Value);
    Assert.Equal(testEmployee.BusinessEntityId, employee.BusinessEntityId);
}
```

### HTTP Client Mocking
```csharp
public class MockHttpMessageHandler : HttpMessageHandler
{
    private readonly Dictionary<string, HttpResponseMessage> _responses = new();
    
    public void SetupResponse(string url, HttpResponseMessage response)
    {
        _responses[url] = response;
    }
    
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var key = request.RequestUri?.ToString() ?? "";
        return Task.FromResult(_responses.GetValueOrDefault(key, new HttpResponseMessage(HttpStatusCode.NotFound)));
    }
}
```

## ?? Mejores Prácticas de Testing

### Principios FIRST
- **F**ast: Pruebas rápidas (< 1s cada una)
- **I**ndependent: Sin dependencias entre pruebas
- **R**epeatable: Resultados consistentes
- **S**elf-Validating: Assert claros y específicos
- **T**imely: Escritas junto con el código

### Naming Convention
```csharp
[Fact]
public void MethodName_StateUnderTest_ExpectedBehavior()
{
    // Arrange - Setup
    // Act - Execute
    // Assert - Verify
}
```

### Data-Driven Tests
```csharp
[Theory]
[InlineData("")]
[InlineData(null)]
[InlineData("   ")]
public async Task Search_WithInvalidSearchTerm_ReturnsBadRequest(string searchTerm)
{
    // Test implementation
}

[Theory]
[MemberData(nameof(GetTestEmployees))]
public void ValidateEmployee_WithTestData_ReturnsExpected(Employee employee, bool expected)
{
    // Test implementation
}

public static IEnumerable<object[]> GetTestEmployees()
{
    yield return new object[] { TestDataHelper.CreateTestEmployee(), true };
    yield return new object[] { new Employee(), false };
}
```

## ?? Debugging Tests

### Test Explorer Configuration
```json
{
    "dotnet-test-explorer.testProjectPath": "**/*Tests.csproj",
    "dotnet-test-explorer.useTreeView": true,
    "dotnet-test-explorer.showCodeLens": true,
    "dotnet-test-explorer.runInParallel": true
}
```

### Debugging Tips
1. **Conditional Breakpoints**: Para datos específicos
2. **Test Output**: Usar `ITestOutputHelper` para logging
3. **Live Unit Testing**: En Visual Studio Enterprise
4. **Test Profiling**: Para identificar pruebas lentas

## ?? Reporting y Documentación

### Test Results Export
```bash
# XML Results
dotnet test --logger "trx;LogFileName=TestResults.trx"

# JSON Results  
dotnet test --logger "json;LogFileName=TestResults.json"

# HTML Report
dotnet test --logger "html;LogFileName=TestReport.html"
```

### Coverage Reports
```bash
# Generate HTML coverage report
reportgenerator -reports:"**/*.xml" -targetdir:"coverage" -reporttypes:Html

# Coverage summary
reportgenerator -reports:"**/*.xml" -targetdir:"coverage" -reporttypes:TextSummary
```

## ?? Roadmap de Testing

### v2.0 Testing Features
- [ ] ?? **Automated UI Testing** con Playwright
- [ ] ?? **Visual Regression Testing** 
- [ ] ?? **Contract Testing** con Pact
- [ ] ?? **Cross-browser Testing**
- [ ] ?? **Mobile API Testing**
- [ ] ?? **Mutation Testing** para validar calidad de tests
- [ ] ?? **Cloud-based Testing** en Azure DevTest Labs
- [ ] ?? **Performance Regression Testing**

---

**Desarrollado siguiendo las mejores prácticas de testing y calidad de software con .NET 8 y xUnit.**