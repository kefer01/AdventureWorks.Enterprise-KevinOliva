using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using AdventureWorks.Enterprise.Api;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Models;
using AdventureWorks.Enterprise.Api.Tests.Helpers;

namespace AdventureWorks.Enterprise.Api.Tests.Integration
{
    public class ApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public ApiIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // Remove the real database context
                    var descriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(DbContextOptions<AdventureWorksDbContext>));
                    if (descriptor != null)
                        services.Remove(descriptor);

                    // Add in-memory database for testing
                    services.AddDbContext<AdventureWorksDbContext>(options =>
                    {
                        options.UseInMemoryDatabase("TestDb");
                    });

                    // Build service provider and seed data
                    var serviceProvider = services.BuildServiceProvider();
                    using var scope = serviceProvider.CreateScope();
                    var context = scope.ServiceProvider.GetRequiredService<AdventureWorksDbContext>();
                    TestDataHelper.SeedCommonTestData(context);
                });
            });

            _client = _factory.CreateClient();
            _client.DefaultRequestHeaders.Add("X-API-Key", "AdventureWorks-API-Key-DEV-2025");
        }

        #region Products API Integration Tests

        [Fact]
        public async Task GET_Products_ReturnsSuccessAndCorrectContentType()
        {
            // Act
            var response = await _client.GetAsync("/api/products");

            // Assert
            response.EnsureSuccessStatusCode();
            response.Content.Headers.ContentType.ToString().Should().Be("application/json; charset=utf-8");

            var content = await response.Content.ReadAsStringAsync();
            var products = JsonSerializer.Deserialize<List<ProductDto>>(content, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            products.Should().NotBeEmpty();
        }

        [Fact]
        public async Task GET_ProductById_ReturnsCorrectProduct()
        {
            // Act
            var response = await _client.GetAsync("/api/products/1");

            // Assert
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var product = JsonSerializer.Deserialize<ProductDto>(content, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            product.Should().NotBeNull();
            product.ProductId.Should().Be(1);
            product.Name.Should().Be("Test Mountain Bike");
        }

        [Fact]
        public async Task GET_ProductSearch_ReturnsMatchingProducts()
        {
            // Act
            var response = await _client.GetAsync("/api/products/search?searchTerm=Mountain");

            // Assert
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var products = JsonSerializer.Deserialize<List<ProductDto>>(content, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            products.Should().NotBeEmpty();
            products.Should().OnlyContain(p => p.Name.Contains("Mountain"));
        }

        [Fact]
        public async Task GET_ActiveProducts_ReturnsOnlyActiveProducts()
        {
            // Act
            var response = await _client.GetAsync("/api/products/active");

            // Assert
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var products = JsonSerializer.Deserialize<List<ProductDto>>(content, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            products.Should().NotBeEmpty();
            products.Should().OnlyContain(p => p.SellStartDate <= DateTime.Now && 
                                              (p.SellEndDate == null || p.SellEndDate > DateTime.Now) &&
                                              p.DiscontinuedDate == null);
        }

        [Fact]
        public async Task GET_LowInventoryProducts_ReturnsProductsWithLowInventory()
        {
            // Act
            var response = await _client.GetAsync("/api/products/low-inventory?threshold=10");

            // Assert
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            content.Should().NotBeEmpty();
        }

        [Fact]
        public async Task POST_Product_CreatesNewProduct()
        {
            // Arrange
            var newProduct = new ProductCreateDto
            {
                Name = "Integration Test Product",
                ProductNumber = "ITP-001",
                MakeFlag = true,
                FinishedGoodsFlag = true,
                Color = "Green",
                SafetyStockLevel = 50,
                ReorderPoint = 25,
                StandardCost = 100.00m,
                ListPrice = 150.00m,
                DaysToManufacture = 5,
                SellStartDate = DateTime.Now
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/products", newProduct);

            // Assert
            response.EnsureSuccessStatusCode();
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);
        }

        #endregion

        #region Customers API Integration Tests

        [Fact]
        public async Task GET_Customers_ReturnsSuccessAndCorrectContentType()
        {
            // Act
            var response = await _client.GetAsync("/api/customers");

            // Assert
            response.EnsureSuccessStatusCode();
            response.Content.Headers.ContentType.ToString().Should().Be("application/json; charset=utf-8");

            var content = await response.Content.ReadAsStringAsync();
            var customers = JsonSerializer.Deserialize<List<CustomerDto>>(content, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            customers.Should().NotBeEmpty();
        }

        [Fact]
        public async Task GET_CustomerById_ReturnsCorrectCustomer()
        {
            // Act
            var response = await _client.GetAsync("/api/customers/1");

            // Assert
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var customer = JsonSerializer.Deserialize<CustomerDto>(content, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            customer.Should().NotBeNull();
            customer.CustomerId.Should().Be(1);
            customer.AccountNumber.Should().Be("AW00000001");
        }

        [Fact]
        public async Task GET_CustomerSearch_ReturnsMatchingCustomers()
        {
            // Act
            var response = await _client.GetAsync("/api/customers/search?searchTerm=AW00000001");

            // Assert
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var customers = JsonSerializer.Deserialize<List<CustomerDto>>(content, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            customers.Should().NotBeEmpty();
            customers.Should().OnlyContain(c => c.AccountNumber.Contains("AW00000001"));
        }

        [Fact]
        public async Task GET_CustomerStatistics_ReturnsStatistics()
        {
            // Act
            var response = await _client.GetAsync("/api/customers/1/statistics");

            // Assert
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            content.Should().NotBeEmpty();
        }

        [Fact]
        public async Task POST_Customer_CreatesNewCustomer()
        {
            // Arrange
            var newCustomer = new CustomerCreateDto
            {
                PersonId = 3,
                TerritoryId = 1
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/customers", newCustomer);

            // Assert
            response.EnsureSuccessStatusCode();
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);
        }

        #endregion

        #region Employees API Integration Tests

        [Fact]
        public async Task GET_Employees_ReturnsSuccessAndCorrectContentType()
        {
            // Act
            var response = await _client.GetAsync("/api/employees");

            // Assert
            response.EnsureSuccessStatusCode();
            response.Content.Headers.ContentType.ToString().Should().Be("application/json; charset=utf-8");

            var content = await response.Content.ReadAsStringAsync();
            var employees = JsonSerializer.Deserialize<List<EmployeeDto>>(content, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            employees.Should().NotBeEmpty();
        }

        [Fact]
        public async Task GET_EmployeeById_ReturnsCorrectEmployee()
        {
            // Act
            var response = await _client.GetAsync("/api/employees/1");

            // Assert
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var employee = JsonSerializer.Deserialize<EmployeeDto>(content, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            employee.Should().NotBeNull();
            employee.BusinessEntityId.Should().Be(1);
            employee.JobTitle.Should().Be("Software Engineer");
        }

        [Fact]
        public async Task GET_EmployeeSearch_ReturnsMatchingEmployees()
        {
            // Act
            var response = await _client.GetAsync("/api/employees/search?searchTerm=Engineer");

            // Assert
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var employees = JsonSerializer.Deserialize<List<EmployeeDto>>(content, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            employees.Should().NotBeEmpty();
            employees.Should().OnlyContain(e => e.JobTitle.Contains("Engineer") || e.LoginId.Contains("Engineer"));
        }

        [Fact]
        public async Task GET_ActiveEmployees_ReturnsOnlyActiveEmployees()
        {
            // Act
            var response = await _client.GetAsync("/api/employees/active");

            // Assert
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var employees = JsonSerializer.Deserialize<List<EmployeeDto>>(content, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            employees.Should().NotBeEmpty();
            employees.Should().OnlyContain(e => e.CurrentFlag);
        }

        [Fact]
        public async Task GET_EmployeesByDepartment_ReturnsEmployeesInDepartment()
        {
            // Act
            var response = await _client.GetAsync("/api/employees/by-department/1");

            // Assert
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var employees = JsonSerializer.Deserialize<List<EmployeeDto>>(content, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            employees.Should().NotBeEmpty();
        }

        [Fact]
        public async Task POST_EmployeeWithPerson_CreatesNewEmployeeAndPerson()
        {
            // Arrange
            var newEmployeeWithPerson = new EmployeeWithPersonCreateDto
            {
                PersonType = "EM",
                NameStyle = false,
                FirstName = "Integration",
                LastName = "Test",
                EmailPromotion = 0,
                NationalIdNumber = "999888777",
                LoginId = @"adventure-works\integration.test",
                JobTitle = "Test Engineer",
                BirthDate = new DateTime(1990, 1, 1),
                MaritalStatus = "S",
                Gender = "M",
                HireDate = DateTime.Now,
                SalariedFlag = true,
                VacationHours = 80,
                SickLeaveHours = 40,
                CurrentFlag = true
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/employees/with-person", newEmployeeWithPerson);

            // Assert
            response.EnsureSuccessStatusCode();
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);
        }

        #endregion

        #region Authentication Tests

        [Fact]
        public async Task GET_WithoutApiKey_ReturnsUnauthorized()
        {
            // Arrange
            var clientWithoutKey = _factory.CreateClient();

            // Act
            var response = await clientWithoutKey.GetAsync("/api/products");

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GET_WithInvalidApiKey_ReturnsUnauthorized()
        {
            // Arrange
            var clientWithInvalidKey = _factory.CreateClient();
            clientWithInvalidKey.DefaultRequestHeaders.Add("X-API-Key", "invalid-key");

            // Act
            var response = await clientWithInvalidKey.GetAsync("/api/products");

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
        }

        #endregion

        #region Error Handling Tests

        [Fact]
        public async Task GET_NonExistentProductById_ReturnsNotFound()
        {
            // Act
            var response = await _client.GetAsync("/api/products/99999");

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task GET_NonExistentCustomerById_ReturnsNotFound()
        {
            // Act
            var response = await _client.GetAsync("/api/customers/99999");

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task GET_NonExistentEmployeeById_ReturnsNotFound()
        {
            // Act
            var response = await _client.GetAsync("/api/employees/99999");

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task POST_ProductWithInvalidData_ReturnsBadRequest()
        {
            // Arrange
            var invalidProduct = new ProductCreateDto
            {
                Name = "", // Invalid: empty name
                ProductNumber = "",
                StandardCost = -1, // Invalid: negative cost
                ListPrice = -1
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/products", invalidProduct);

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
        }

        #endregion
    }
}