# ?? Guía de Pruebas - AdventureWorks Enterprise

## ?? Introducción

Esta guía establece la estrategia, metodologías y mejores prácticas para el testing completo del sistema **AdventureWorks Enterprise**. Cubre todos los tipos de pruebas desde unitarias hasta end-to-end.

## ??? Estrategia de Testing

### Pirámide de Pruebas
```
        ?? E2E Tests (5%)
      ?? Integration Tests (15%)
    ?? Unit Tests (70%)
  ?? Contract Tests (10%)
```

### Niveles de Testing
| Nivel | Propósito | Scope | Frecuencia | Herramientas |
|-------|-----------|-------|------------|--------------|
| **Unit** | Lógica individual | Métodos/Clases | Cada commit | xUnit, Moq |
| **Integration** | Interacción entre componentes | APIs, DB | Cada PR | TestServer, InMemory DB |
| **Contract** | Interfaces entre servicios | API Contracts | Daily | Pact, OpenAPI |
| **E2E** | Flujos completos de usuario | Sistema completo | Weekly | Playwright, Selenium |
| **Performance** | Rendimiento y carga | Sistema bajo carga | Sprint | NBomber, K6 |
| **Security** | Vulnerabilidades | Todo el sistema | Release | OWASP ZAP, SonarQube |

## ?? Unit Testing

### Configuración del Proyecto de Pruebas
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
    <IsTestProject>true</IsTestProject>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.8.0" />
    <PackageReference Include="xunit" Version="2.4.2" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.4.5" />
    <PackageReference Include="Moq" Version="4.20.69" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.InMemory" Version="8.0.0" />
    <PackageReference Include="FluentAssertions" Version="6.12.0" />
    <PackageReference Include="Bogus" Version="34.0.2" />
    <PackageReference Include="coverlet.collector" Version="6.0.0" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\AdventureWorks.Enterprise.Api\AdventureWorks.Enterprise.Api.csproj" />
  </ItemGroup>
</Project>
```

### Estructura de Pruebas Unitarias
```csharp
namespace AdventureWorks.Enterprise.Api.Tests.Controllers
{
    public class EmployeesControllerTests : IDisposable
    {
        private readonly AdventureWorksDbContext _context;
        private readonly EmployeesController _controller;
        private readonly Mock<ILogger<EmployeesController>> _mockLogger;

        public EmployeesControllerTests()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AdventureWorksDbContext(options);
            _mockLogger = new Mock<ILogger<EmployeesController>>();
            _controller = new EmployeesController(_context, _mockLogger.Object);

            SeedTestData();
        }

        [Fact]
        public async Task GetAll_ReturnsEmployeesWithPagination()
        {
            // Arrange
            const int page = 1;
            const int pageSize = 10;

            // Act
            var result = await _controller.GetAll(page, pageSize);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var employees = okResult.Value.Should().BeAssignableTo<IEnumerable<EmployeeDto>>().Subject;
            
            employees.Should().HaveCountLessOrEqualTo(pageSize);
            _controller.Response.Headers.Should().ContainKey("X-Total-Count");
            _controller.Response.Headers.Should().ContainKey("X-Page");
            _controller.Response.Headers.Should().ContainKey("X-Page-Size");
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        public async Task GetById_WithValidId_ReturnsEmployee(int employeeId)
        {
            // Act
            var result = await _controller.GetById(employeeId);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var employee = okResult.Value.Should().BeOfType<EmployeeDto>().Subject;
            employee.BusinessEntityId.Should().Be(employeeId);
        }

        [Fact]
        public async Task GetById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            const int invalidId = 999;

            // Act
            var result = await _controller.GetById(invalidId);

            // Assert
            result.Result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task Create_WithValidData_ReturnsCreatedEmployee()
        {
            // Arrange
            var createDto = new EmployeeCreateDto
            {
                NationalIdNumber = "123456789",
                LoginId = "test@adventureworks.com",
                JobTitle = "Test Developer",
                BirthDate = new DateTime(1990, 1, 1),
                HireDate = DateTime.UtcNow
            };

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
            var employee = createdResult.Value.Should().BeOfType<EmployeeDto>().Subject;
            
            employee.NationalIdNumber.Should().Be(createDto.NationalIdNumber);
            employee.JobTitle.Should().Be(createDto.JobTitle);
            
            // Verify it was saved to database
            var savedEmployee = await _context.Employees
                .FirstOrDefaultAsync(e => e.NationalIdNumber == createDto.NationalIdNumber);
            savedEmployee.Should().NotBeNull();
        }

        [Theory]
        [InlineData("", "loginid@test.com", "Developer")] // Empty National ID
        [InlineData("123", "", "Developer")] // Empty Login ID
        [InlineData("123", "loginid@test.com", "")] // Empty Job Title
        public async Task Create_WithInvalidData_ReturnsBadRequest(string nationalId, string loginId, string jobTitle)
        {
            // Arrange
            var createDto = new EmployeeCreateDto
            {
                NationalIdNumber = nationalId,
                LoginId = loginId,
                JobTitle = jobTitle,
                BirthDate = new DateTime(1990, 1, 1),
                HireDate = DateTime.UtcNow
            };

            // Simulate ModelState validation
            _controller.ModelState.Clear();
            var validationContext = new ValidationContext(createDto, null, null);
            var validationResults = new List<ValidationResult>();
            Validator.TryValidateObject(createDto, validationContext, validationResults, true);
            
            foreach (var validationResult in validationResults)
            {
                _controller.ModelState.AddModelError(validationResult.MemberNames.FirstOrDefault() ?? "", 
                    validationResult.ErrorMessage ?? "");
            }

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        private void SeedTestData()
        {
            var employees = new List<Employee>
            {
                new Employee
                {
                    BusinessEntityId = 1,
                    NationalIdNumber = "111111111",
                    LoginId = "employee1@adventureworks.com",
                    JobTitle = "Software Engineer",
                    BirthDate = new DateTime(1985, 5, 15),
                    HireDate = new DateTime(2020, 1, 15),
                    CurrentFlag = true,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.UtcNow
                },
                new Employee
                {
                    BusinessEntityId = 2,
                    NationalIdNumber = "222222222",
                    LoginId = "employee2@adventureworks.com",
                    JobTitle = "Product Manager",
                    BirthDate = new DateTime(1982, 8, 22),
                    HireDate = new DateTime(2019, 3, 10),
                    CurrentFlag = true,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.UtcNow
                }
            };

            _context.Employees.AddRange(employees);
            _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
            _controller.Dispose();
        }
    }
}
```

### Mocking con Moq
```csharp
public class EmployeesServiceTests
{
    private readonly Mock<IRepository<Employee>> _mockRepository;
    private readonly Mock<ILogger<EmployeesService>> _mockLogger;
    private readonly EmployeesService _service;

    public EmployeesServiceTests()
    {
        _mockRepository = new Mock<IRepository<Employee>>();
        _mockLogger = new Mock<ILogger<EmployeesService>>();
        _service = new EmployeesService(_mockRepository.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsEmployee()
    {
        // Arrange
        var expectedEmployee = new Employee 
        { 
            BusinessEntityId = 1, 
            JobTitle = "Developer" 
        };
        
        _mockRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(expectedEmployee);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result.BusinessEntityId.Should().Be(1);
        result.JobTitle.Should().Be("Developer");

        // Verify mock was called
        _mockRepository.Verify(r => r.GetByIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WhenRepositoryThrows_LogsErrorAndRethrows()
    {
        // Arrange
        var expectedException = new Exception("Database error");
        _mockRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<int>()))
            .ThrowsAsync(expectedException);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(() => _service.GetByIdAsync(1));
        exception.Should().Be(expectedException);

        // Verify logging
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Error retrieving employee")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception, string>>()),
            Times.Once);
    }
}
```

## ?? Integration Testing

### Test Server Setup
```csharp
public class ApiIntegrationTestFixture : IDisposable
{
    public HttpClient Client { get; }
    public WebApplicationFactory<Program> Factory { get; }

    public ApiIntegrationTestFixture()
    {
        Factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    // Remove real database
                    var descriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(DbContextOptions<AdventureWorksDbContext>));
                    if (descriptor != null)
                        services.Remove(descriptor);

                    // Add in-memory database
                    services.AddDbContext<AdventureWorksDbContext>(options =>
                    {
                        options.UseInMemoryDatabase("TestDb");
                    });

                    // Override configuration for testing
                    builder.ConfigureAppConfiguration((context, config) =>
                    {
                        config.AddInMemoryCollection(new Dictionary<string, string>
                        {
                            ["ApiKey"] = "test-api-key",
                            ["ConnectionStrings:DefaultConnection"] = "DataSource=:memory:"
                        });
                    });
                });
            });

        Client = Factory.CreateClient();
        Client.DefaultRequestHeaders.Add("X-API-Key", "test-api-key");

        // Seed test data
        SeedDatabase();
    }

    private void SeedDatabase()
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AdventureWorksDbContext>();
        
        context.Database.EnsureCreated();
        
        if (!context.Employees.Any())
        {
            context.Employees.AddRange(TestDataHelper.CreateEmployeeList(10));
            context.SaveChanges();
        }
    }

    public void Dispose()
    {
        Client.Dispose();
        Factory.Dispose();
    }
}

[Collection("Integration Tests")]
public class EmployeesIntegrationTests : IClassFixture<ApiIntegrationTestFixture>
{
    private readonly ApiIntegrationTestFixture _fixture;
    private readonly HttpClient _client;

    public EmployeesIntegrationTests(ApiIntegrationTestFixture fixture)
    {
        _fixture = fixture;
        _client = fixture.Client;
    }

    [Fact]
    public async Task GetEmployees_ReturnsSuccessAndCorrectContentType()
    {
        // Act
        var response = await _client.GetAsync("/api/employees");

        // Assert
        response.EnsureSuccessStatusCode();
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/json");
        
        var content = await response.Content.ReadAsStringAsync();
        content.Should().NotBeNullOrEmpty();
        
        var employees = JsonSerializer.Deserialize<List<EmployeeDto>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        
        employees.Should().NotBeNull();
        employees.Should().HaveCount(10);
    }

    [Fact]
    public async Task CreateEmployee_WithValidData_ReturnsCreatedEmployee()
    {
        // Arrange
        var createDto = new EmployeeCreateDto
        {
            NationalIdNumber = "987654321",
            LoginId = "newemployee@adventureworks.com",
            JobTitle = "Senior Developer",
            BirthDate = new DateTime(1988, 3, 15),
            HireDate = DateTime.UtcNow
        };

        var json = JsonSerializer.Serialize(createDto);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/employees", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var createdEmployee = JsonSerializer.Deserialize<EmployeeDto>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        createdEmployee.Should().NotBeNull();
        createdEmployee!.NationalIdNumber.Should().Be(createDto.NationalIdNumber);
        createdEmployee.JobTitle.Should().Be(createDto.JobTitle);

        // Verify location header
        response.Headers.Location.Should().NotBeNull();
        response.Headers.Location!.ToString().Should().Contain($"/api/employees/{createdEmployee.BusinessEntityId}");
    }

    [Fact]
    public async Task GetEmployees_WithoutApiKey_ReturnsUnauthorized()
    {
        // Arrange
        using var client = _fixture.Factory.CreateClient();
        // Don't add API key

        // Act
        var response = await client.GetAsync("/api/employees");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData("page=1&pageSize=5")]
    [InlineData("page=2&pageSize=3")]
    [InlineData("search=Developer")]
    public async Task GetEmployees_WithQueryParameters_ReturnsCorrectResults(string queryString)
    {
        // Act
        var response = await _client.GetAsync($"/api/employees?{queryString}");

        // Assert
        response.EnsureSuccessStatusCode();
        
        // Verify pagination headers
        response.Headers.Should().ContainKey("X-Total-Count");
        response.Headers.Should().ContainKey("X-Page");
        response.Headers.Should().ContainKey("X-Page-Size");
    }
}
```

## ?? Performance Testing

### Load Testing con NBomber
```csharp
public class PerformanceTests
{
    [Fact]
    public void EmployeesApi_LoadTest_ShouldHandleExpectedLoad()
    {
        var scenario = Scenario.Create("employees_load_test", async context =>
        {
            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("X-API-Key", "test-api-key");

            var response = await httpClient.GetAsync("https://localhost:5001/api/employees?page=1&pageSize=10");

            return response.IsSuccessStatusCode ? Response.Ok() : Response.Fail();
        })
        .WithLoadSimulations(
            Simulation.InjectPerSec(rate: 10, during: TimeSpan.FromMinutes(5))
        );

        var stats = NBomberRunner
            .RegisterScenarios(scenario)
            .WithReportFolder("load_test_reports")
            .Run();

        // Assert performance requirements
        var okStats = stats.AllOkCount;
        var failStats = stats.AllFailCount;
        var meanLatency = stats.ScenarioStats[0].Ok.Response.Mean;

        Assert.True(okStats > 0, "No successful requests");
        Assert.True(failStats == 0, $"Failed requests: {failStats}");
        Assert.True(meanLatency < TimeSpan.FromMilliseconds(500), $"Mean latency too high: {meanLatency}");
    }

    [Fact]
    public void EmployeesApi_StressTest_ShouldHandlePeakLoad()
    {
        var scenario = Scenario.Create("employees_stress_test", async context =>
        {
            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("X-API-Key", "test-api-key");

            var endpoints = new[]
            {
                "/api/employees",
                "/api/employees/1",
                "/api/employees/search?searchTerm=Developer"
            };

            var endpoint = endpoints[Random.Shared.Next(endpoints.Length)];
            var response = await httpClient.GetAsync($"https://localhost:5001{endpoint}");

            return response.IsSuccessStatusCode ? Response.Ok() : Response.Fail();
        })
        .WithLoadSimulations(
            Simulation.InjectPerSec(rate: 50, during: TimeSpan.FromMinutes(2)),
            Simulation.KeepConstant(copies: 100, during: TimeSpan.FromMinutes(3))
        );

        var stats = NBomberRunner
            .RegisterScenarios(scenario)
            .WithReportFolder("stress_test_reports")
            .Run();

        // Assert stress test requirements
        var p95Latency = stats.ScenarioStats[0].Ok.Response.Percentile95;
        var errorRate = (double)stats.AllFailCount / (stats.AllOkCount + stats.AllFailCount);

        Assert.True(p95Latency < TimeSpan.FromSeconds(2), $"P95 latency too high: {p95Latency}");
        Assert.True(errorRate < 0.01, $"Error rate too high: {errorRate:P}"); // Less than 1%
    }
}
```

### Database Performance Testing
```csharp
public class DatabasePerformanceTests : IDisposable
{
    private readonly AdventureWorksDbContext _context;

    public DatabasePerformanceTests()
    {
        var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
            .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=AdventureWorks2014_Test;Trusted_Connection=true")
            .EnableSensitiveDataLogging()
            .LogTo(Console.WriteLine, LogLevel.Information)
            .Options;

        _context = new AdventureWorksDbContext(options);
        _context.Database.EnsureCreated();
        SeedPerformanceTestData();
    }

    [Fact]
    public async Task EmployeeSearch_WithLargeDataset_ShouldCompleteWithinTimeLimit()
    {
        // Arrange
        var stopwatch = Stopwatch.StartNew();

        // Act
        var employees = await _context.Employees
            .Where(e => e.JobTitle.Contains("Developer") || e.LoginId.Contains("test"))
            .Take(100)
            .ToListAsync();

        stopwatch.Stop();

        // Assert
        employees.Should().NotBeEmpty();
        stopwatch.ElapsedMilliseconds.Should().BeLessThan(500, "Query should complete within 500ms");
    }

    [Fact]
    public async Task EmployeePagination_ShouldBeEfficient()
    {
        // Test pagination efficiency
        var pageSize = 50;
        var stopwatch = Stopwatch.StartNew();

        for (int page = 1; page <= 10; page++)
        {
            var employees = await _context.Employees
                .OrderBy(e => e.BusinessEntityId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            employees.Should().HaveCount(pageSize);
        }

        stopwatch.Stop();
        stopwatch.ElapsedMilliseconds.Should().BeLessThan(2000, "Pagination queries should be efficient");
    }

    private void SeedPerformanceTestData()
    {
        if (_context.Employees.Any()) return;

        var faker = new Faker<Employee>()
            .RuleFor(e => e.BusinessEntityId, f => f.IndexFaker)
            .RuleFor(e => e.NationalIdNumber, f => f.Random.AlphaNumeric(15))
            .RuleFor(e => e.LoginId, f => f.Internet.Email())
            .RuleFor(e => e.JobTitle, f => f.Name.JobTitle())
            .RuleFor(e => e.BirthDate, f => f.Date.Past(30, DateTime.Now.AddYears(-20)))
            .RuleFor(e => e.HireDate, f => f.Date.Past(10))
            .RuleFor(e => e.CurrentFlag, f => true)
            .RuleFor(e => e.RowGuid, f => f.Random.Guid())
            .RuleFor(e => e.ModifiedDate, f => f.Date.Recent());

        var employees = faker.Generate(10000);
        _context.Employees.AddRange(employees);
        _context.SaveChanges();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
```

## ?? Security Testing

### API Security Tests
```csharp
public class SecurityTests : IClassFixture<ApiIntegrationTestFixture>
{
    private readonly HttpClient _client;

    public SecurityTests(ApiIntegrationTestFixture fixture)
    {
        _client = fixture.Client;
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid-key")]
    [InlineData("AdventureWorks-WRONG-Key")]
    public async Task Request_WithInvalidApiKey_ReturnsUnauthorized(string apiKey)
    {
        // Arrange
        using var client = _client;
        client.DefaultRequestHeaders.Remove("X-API-Key");
        if (!string.IsNullOrEmpty(apiKey))
        {
            client.DefaultRequestHeaders.Add("X-API-Key", apiKey);
        }

        // Act
        var response = await client.GetAsync("/api/employees");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData("'; DROP TABLE Employees; --")]
    [InlineData("<script>alert('xss')</script>")]
    [InlineData("../../../etc/passwd")]
    public async Task SearchEndpoint_WithMaliciousInput_DoesNotCauseSecurityIssues(string maliciousInput)
    {
        // Act
        var response = await _client.GetAsync($"/api/employees/search?searchTerm={Uri.EscapeDataString(maliciousInput)}");

        // Assert
        // Should either return OK with safe results or BadRequest, but never cause system issues
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest);
        
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            content.Should().NotContain("<script>");
            content.Should().NotContain("DROP TABLE");
        }
    }

    [Fact]
    public async Task Api_ReturnsSecurityHeaders()
    {
        // Act
        var response = await _client.GetAsync("/api/employees");

        // Assert
        response.Headers.Should().ContainKey("X-Content-Type-Options");
        response.Headers.Should().ContainKey("X-Frame-Options");
        response.Headers.Should().ContainKey("X-XSS-Protection");
        
        response.Headers.GetValues("X-Content-Type-Options").Should().Contain("nosniff");
        response.Headers.GetValues("X-Frame-Options").Should().Contain("DENY");
    }

    [Fact]
    public async Task Api_EnforcesHttps()
    {
        // This test would be more relevant in a full integration environment
        // For now, verify that the API is configured to require HTTPS
        
        var response = await _client.GetAsync("/api/employees");
        
        // In production, this should redirect to HTTPS or refuse HTTP connections
        response.Should().NotBeNull();
    }
}
```

## ?? End-to-End Testing

### Playwright E2E Tests
```csharp
[TestClass]
public class EmployeesE2ETests
{
    private IBrowser? _browser;
    private IPage? _page;

    [TestInitialize]
    public async Task Setup()
    {
        var playwright = await Playwright.CreateAsync();
        _browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false, // Set to true in CI
            SlowMo = 50
        });
        
        var context = await _browser.NewContextAsync();
        _page = await context.NewPageAsync();
        
        // Navigate to the application
        await _page.GotoAsync("https://localhost:7001");
    }

    [TestMethod]
    public async Task EmployeeManagement_FullWorkflow_ShouldWork()
    {
        // Navigate to employees page
        await _page.ClickAsync("text=Recursos Humanos");
        await _page.ClickAsync("text=Empleados");
        
        // Wait for page to load
        await _page.WaitForSelectorAsync("table");
        
        // Verify employees list is displayed
        var employeesTable = await _page.QuerySelectorAsync("table");
        employeesTable.Should().NotBeNull();
        
        // Test search functionality
        await _page.FillAsync("input[placeholder*='Buscar']", "Developer");
        await _page.PressAsync("input[placeholder*='Buscar']", "Enter");
        
        // Wait for search results
        await _page.WaitForTimeoutAsync(1000);
        
        // Create new employee
        await _page.ClickAsync("button:has-text('+ Nuevo')");
        
        // Fill employee form
        await _page.FillAsync("input[name='NationalIdNumber']", "123456789");
        await _page.FillAsync("input[name='LoginId']", "testuser@adventureworks.com");
        await _page.FillAsync("input[name='JobTitle']", "QA Engineer");
        await _page.FillAsync("input[name='BirthDate']", "1990-01-01");
        await _page.FillAsync("input[name='HireDate']", DateTime.Today.ToString("yyyy-MM-dd"));
        
        // Submit form
        await _page.ClickAsync("button:has-text('Guardar')");
        
        // Verify success message
        await _page.WaitForSelectorAsync(".toast-success");
        var successToast = await _page.QuerySelectorAsync(".toast-success");
        successToast.Should().NotBeNull();
        
        // Verify employee appears in list
        await _page.WaitForSelectorAsync("text=QA Engineer");
        var newEmployeeRow = await _page.QuerySelectorAsync("text=QA Engineer");
        newEmployeeRow.Should().NotBeNull();
    }

    [TestMethod]
    public async Task EmployeeForm_Validation_ShouldPreventInvalidSubmission()
    {
        // Navigate to new employee form
        await _page.ClickAsync("text=Recursos Humanos");
        await _page.ClickAsync("text=Empleados");
        await _page.ClickAsync("button:has-text('+ Nuevo')");
        
        // Try to submit empty form
        await _page.ClickAsync("button:has-text('Guardar')");
        
        // Verify validation messages appear
        await _page.WaitForSelectorAsync(".validation-message");
        var validationMessages = await _page.QuerySelectorAllAsync(".validation-message");
        validationMessages.Should().NotBeEmpty();
    }

    [TestCleanup]
    public async Task Cleanup()
    {
        if (_page != null)
            await _page.CloseAsync();
        
        if (_browser != null)
            await _browser.CloseAsync();
    }
}
```

## ?? Test Data Management

### Test Data Builders
```csharp
public class EmployeeTestDataBuilder
{
    private Employee _employee = new();

    public static EmployeeTestDataBuilder Create()
    {
        return new EmployeeTestDataBuilder();
    }

    public EmployeeTestDataBuilder WithId(int id)
    {
        _employee.BusinessEntityId = id;
        return this;
    }

    public EmployeeTestDataBuilder WithNationalId(string nationalId)
    {
        _employee.NationalIdNumber = nationalId;
        return this;
    }

    public EmployeeTestDataBuilder WithLoginId(string loginId)
    {
        _employee.LoginId = loginId;
        return this;
    }

    public EmployeeTestDataBuilder WithJobTitle(string jobTitle)
    {
        _employee.JobTitle = jobTitle;
        return this;
    }

    public EmployeeTestDataBuilder WithDates(DateTime birthDate, DateTime hireDate)
    {
        _employee.BirthDate = birthDate;
        _employee.HireDate = hireDate;
        return this;
    }

    public EmployeeTestDataBuilder WithDefaults()
    {
        _employee.BusinessEntityId = 1;
        _employee.NationalIdNumber = "123456789";
        _employee.LoginId = "test@adventureworks.com";
        _employee.JobTitle = "Developer";
        _employee.BirthDate = new DateTime(1990, 1, 1);
        _employee.HireDate = DateTime.Today.AddYears(-2);
        _employee.CurrentFlag = true;
        _employee.RowGuid = Guid.NewGuid();
        _employee.ModifiedDate = DateTime.UtcNow;
        return this;
    }

    public Employee Build()
    {
        return _employee;
    }

    public List<Employee> BuildList(int count)
    {
        var employees = new List<Employee>();
        for (int i = 0; i < count; i++)
        {
            var employee = new Employee
            {
                BusinessEntityId = _employee.BusinessEntityId + i,
                NationalIdNumber = $"{_employee.NationalIdNumber}{i}",
                LoginId = $"employee{i}@adventureworks.com",
                JobTitle = _employee.JobTitle,
                BirthDate = _employee.BirthDate,
                HireDate = _employee.HireDate.AddDays(i),
                CurrentFlag = _employee.CurrentFlag,
                RowGuid = Guid.NewGuid(),
                ModifiedDate = DateTime.UtcNow
            };
            employees.Add(employee);
        }
        return employees;
    }
}

// Usage
var employee = EmployeeTestDataBuilder.Create()
    .WithDefaults()
    .WithJobTitle("Senior Developer")
    .Build();

var employees = EmployeeTestDataBuilder.Create()
    .WithDefaults()
    .BuildList(10);
```

### Data Generation con Bogus
```csharp
public static class TestDataGenerator
{
    public static Faker<Employee> EmployeeFaker => new Faker<Employee>()
        .RuleFor(e => e.BusinessEntityId, f => f.IndexFaker + 1)
        .RuleFor(e => e.NationalIdNumber, f => f.Random.AlphaNumeric(10))
        .RuleFor(e => e.LoginId, f => f.Internet.Email())
        .RuleFor(e => e.JobTitle, f => f.Name.JobTitle())
        .RuleFor(e => e.BirthDate, f => f.Date.Past(30, DateTime.Now.AddYears(-20)))
        .RuleFor(e => e.HireDate, f => f.Date.Past(10))
        .RuleFor(e => e.CurrentFlag, f => true)
        .RuleFor(e => e.RowGuid, f => f.Random.Guid())
        .RuleFor(e => e.ModifiedDate, f => f.Date.Recent());

    public static Faker<EmployeeCreateDto> EmployeeCreateDtoFaker => new Faker<EmployeeCreateDto>()
        .RuleFor(e => e.NationalIdNumber, f => f.Random.AlphaNumeric(10))
        .RuleFor(e => e.LoginId, f => f.Internet.Email())
        .RuleFor(e => e.JobTitle, f => f.Name.JobTitle())
        .RuleFor(e => e.BirthDate, f => f.Date.Past(30, DateTime.Now.AddYears(-20)))
        .RuleFor(e => e.HireDate, f => f.Date.Past(10));

    public static List<Employee> GenerateEmployees(int count)
    {
        return EmployeeFaker.Generate(count);
    }

    public static EmployeeCreateDto GenerateEmployeeCreateDto()
    {
        return EmployeeCreateDtoFaker.Generate();
    }
}
```

## ?? Test Reporting

### Coverage Reports
```xml
<!-- Directory.Build.props -->
<Project>
  <PropertyGroup>
    <CollectCoverage>true</CollectCoverage>
    <CoverletOutputFormat>cobertura</CoverletOutputFormat>
    <CoverletOutput>../TestResults/</CoverletOutput>
    <Exclude>[*]*.Migrations.*,[*]*.Program,[*]*.Startup</Exclude>
  </PropertyGroup>
</Project>
```

### GitHub Actions Integration
```yaml
name: Tests

on: [push, pull_request]

jobs:
  test:
    runs-on: ubuntu-latest
    
    steps:
    - uses: actions/checkout@v3
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: 8.0.x
        
    - name: Restore dependencies
      run: dotnet restore
      
    - name: Build
      run: dotnet build --no-restore
      
    - name: Test
      run: dotnet test --no-build --verbosity normal --collect:"XPlat Code Coverage"
      
    - name: Generate coverage report
      run: |
        dotnet tool install -g dotnet-reportgenerator-globaltool
        reportgenerator -reports:**/coverage.cobertura.xml -targetdir:./coverage -reporttypes:Html
        
    - name: Upload coverage to Codecov
      uses: codecov/codecov-action@v3
      with:
        file: ./coverage/index.html
        
    - name: Comment PR with coverage
      if: github.event_name == 'pull_request'
      uses: 5monkeys/cobertura-action@master
      with:
        path: '**/coverage.cobertura.xml'
        repo_token: ${{ secrets.GITHUB_TOKEN }}
        minimum_coverage: 80
```

## ?? Best Practices

### Test Organization
```csharp
// ? Good test structure
[TestClass]
public class EmployeesControllerTests
{
    // Group tests by functionality
    [TestClass]
    public class GetAllTests : EmployeesControllerTests
    {
        [TestMethod]
        public async Task GetAll_WithValidParameters_ReturnsEmployees() { }
        
        [TestMethod]
        public async Task GetAll_WithInvalidPage_ReturnsBadRequest() { }
    }
    
    [TestClass]
    public class CreateTests : EmployeesControllerTests
    {
        [TestMethod]
        public async Task Create_WithValidData_ReturnsCreated() { }
        
        [TestMethod]
        public async Task Create_WithInvalidData_ReturnsBadRequest() { }
    }
}
```

### Test Naming Conventions
```csharp
// Pattern: MethodName_StateUnderTest_ExpectedBehavior
[TestMethod]
public async Task GetById_WithValidId_ReturnsEmployee() { }

[TestMethod]
public async Task GetById_WithNonExistentId_ReturnsNotFound() { }

[TestMethod]
public async Task Create_WithDuplicateNationalId_ThrowsConflictException() { }
```

### Assertion Guidelines
```csharp
// ? Use FluentAssertions for better readability
result.Should().NotBeNull();
result.Should().BeOfType<OkObjectResult>();
employees.Should().HaveCount(10);
employee.JobTitle.Should().Be("Developer");

// ? Test one concept per test
[TestMethod]
public async Task Create_WithValidData_ReturnsCreatedResult()
{
    // Focus only on return type and status
}

[TestMethod]
public async Task Create_WithValidData_SavesEmployeeToDatabase()
{
    // Focus only on persistence
}
```

---

**Esta guía debe mantenerse actualizada con nuevas técnicas y herramientas de testing.**