using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;
using FluentAssertions;
using AdventureWorks.Enterprise.Api;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Data.Entities;
using AdventureWorks.Enterprise.Api.Tests.Helpers;

namespace AdventureWorks.Enterprise.Api.Tests.Performance
{
    public class ApiPerformanceTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public ApiPerformanceTests(WebApplicationFactory<Program> factory)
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
                        options.UseInMemoryDatabase("PerformanceTestDb");
                    });

                    // Build service provider and seed large amount of test data
                    var serviceProvider = services.BuildServiceProvider();
                    using var scope = serviceProvider.CreateScope();
                    var context = scope.ServiceProvider.GetRequiredService<AdventureWorksDbContext>();
                    SeedLargeTestDataSet(context);
                });
            });

            _client = _factory.CreateClient();
            _client.DefaultRequestHeaders.Add("X-API-Key", "AdventureWorks-API-Key-DEV-2025");
        }

        private static void SeedLargeTestDataSet(AdventureWorksDbContext context)
        {
            TestDataHelper.SeedCommonTestData(context);
            
            // Add more test data for performance testing
            SeedLargeProductDataSet(context);
            SeedLargeCustomerDataSet(context);
            SeedLargeEmployeeDataSet(context);
            
            context.SaveChanges();
        }

        private static void SeedLargeProductDataSet(AdventureWorksDbContext context)
        {
            var products = new List<Product>();
            for (int i = 100; i < 1000; i++)
            {
                products.Add(new Product
                {
                    ProductId = i,
                    Name = $"Performance Test Product {i}",
                    ProductNumber = $"PTP-{i:000}",
                    MakeFlag = i % 2 == 0,
                    FinishedGoodsFlag = true,
                    Color = i % 3 == 0 ? "Red" : i % 3 == 1 ? "Blue" : "Green",
                    SafetyStockLevel = (short)(i % 100),
                    ReorderPoint = (short)(i % 50),
                    StandardCost = i * 1.5m,
                    ListPrice = i * 2.5m,
                    DaysToManufacture = i % 30,
                    SellStartDate = DateTime.Now.AddDays(-i),
                    ModifiedDate = DateTime.Now,
                    RowGuid = Guid.NewGuid()
                });
            }
            context.Products.AddRange(products);
        }

        private static void SeedLargeCustomerDataSet(AdventureWorksDbContext context)
        {
            var businessEntities = new List<BusinessEntity>();
            var persons = new List<Person>();
            var customers = new List<Customer>();

            for (int i = 100; i < 1000; i++)
            {
                businessEntities.Add(new BusinessEntity
                {
                    BusinessEntityId = i,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                });

                persons.Add(new Person
                {
                    BusinessEntityId = i,
                    PersonType = "IN",
                    NameStyle = false,
                    FirstName = $"Customer{i}",
                    LastName = $"LastName{i}",
                    EmailPromotion = i % 4,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                });

                customers.Add(new Customer
                {
                    CustomerId = i,
                    PersonId = i,
                    TerritoryId = (i % 10) + 1,
                    AccountNumber = $"AW{i:D8}",
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                });
            }

            context.BusinessEntities.AddRange(businessEntities);
            context.Persons.AddRange(persons);
            context.Customers.AddRange(customers);
        }

        private static void SeedLargeEmployeeDataSet(AdventureWorksDbContext context)
        {
            var businessEntities = new List<BusinessEntity>();
            var persons = new List<Person>();
            var employees = new List<Employee>();

            for (int i = 1000; i < 1500; i++)
            {
                businessEntities.Add(new BusinessEntity
                {
                    BusinessEntityId = i,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                });

                persons.Add(new Person
                {
                    BusinessEntityId = i,
                    PersonType = "EM",
                    NameStyle = false,
                    FirstName = $"Employee{i}",
                    LastName = $"LastName{i}",
                    EmailPromotion = i % 4,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                });

                employees.Add(new Employee
                {
                    BusinessEntityId = i,
                    NationalIdNumber = $"{i}",
                    LoginId = $@"adventure-works\employee{i}",
                    JobTitle = i % 3 == 0 ? "Developer" : i % 3 == 1 ? "Manager" : "Analyst",
                    BirthDate = DateTime.Now.AddYears(-30 - (i % 20)),
                    MaritalStatus = i % 2 == 0 ? "S" : "M",
                    Gender = i % 2 == 0 ? "M" : "F",
                    HireDate = DateTime.Now.AddDays(-i),
                    SalariedFlag = i % 2 == 0,
                    VacationHours = (short)(i % 200),
                    SickLeaveHours = (short)(i % 100),
                    CurrentFlag = i % 10 != 0, // 90% active
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                });
            }

            context.BusinessEntities.AddRange(businessEntities);
            context.Persons.AddRange(persons);
            context.Employees.AddRange(employees);
        }

        [Fact]
        public async Task GET_AllProducts_WithLargeDataset_CompletesWithinReasonableTime()
        {
            // Arrange
            var stopwatch = Stopwatch.StartNew();

            // Act
            var response = await _client.GetAsync("/api/products?pageSize=100");

            // Assert
            stopwatch.Stop();
            response.EnsureSuccessStatusCode();
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(2000, "API should respond within 2 seconds");

            // Verify pagination headers
            response.Headers.Should().ContainKey("X-Total-Count");
            response.Headers.Should().ContainKey("X-Page");
            response.Headers.Should().ContainKey("X-Page-Size");
        }

        [Fact]
        public async Task GET_ProductSearch_WithLargeDataset_CompletesWithinReasonableTime()
        {
            // Arrange
            var stopwatch = Stopwatch.StartNew();

            // Act
            var response = await _client.GetAsync("/api/products/search?searchTerm=Performance&pageSize=50");

            // Assert
            stopwatch.Stop();
            response.EnsureSuccessStatusCode();
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(1500, "Search should respond within 1.5 seconds");
        }

        [Fact]
        public async Task GET_AllCustomers_WithLargeDataset_CompletesWithinReasonableTime()
        {
            // Arrange
            var stopwatch = Stopwatch.StartNew();

            // Act
            var response = await _client.GetAsync("/api/customers?pageSize=100");

            // Assert
            stopwatch.Stop();
            response.EnsureSuccessStatusCode();
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(2000, "API should respond within 2 seconds");

            // Verify pagination headers
            response.Headers.Should().ContainKey("X-Total-Count");
            response.Headers.Should().ContainKey("X-Page");
            response.Headers.Should().ContainKey("X-Page-Size");
        }

        [Fact]
        public async Task GET_CustomerSearch_WithLargeDataset_CompletesWithinReasonableTime()
        {
            // Arrange
            var stopwatch = Stopwatch.StartNew();

            // Act
            var response = await _client.GetAsync("/api/customers/search?searchTerm=AW000001&pageSize=50");

            // Assert
            stopwatch.Stop();
            response.EnsureSuccessStatusCode();
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(1500, "Search should respond within 1.5 seconds");
        }

        [Fact]
        public async Task GET_AllEmployees_WithLargeDataset_CompletesWithinReasonableTime()
        {
            // Arrange
            var stopwatch = Stopwatch.StartNew();

            // Act
            var response = await _client.GetAsync("/api/employees?pageSize=100");

            // Assert
            stopwatch.Stop();
            response.EnsureSuccessStatusCode();
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(2000, "API should respond within 2 seconds");

            // Verify pagination headers
            response.Headers.Should().ContainKey("X-Total-Count");
            response.Headers.Should().ContainKey("X-Page");
            response.Headers.Should().ContainKey("X-Page-Size");
        }

        [Fact]
        public async Task GET_EmployeeSearch_WithLargeDataset_CompletesWithinReasonableTime()
        {
            // Arrange
            var stopwatch = Stopwatch.StartNew();

            // Act
            var response = await _client.GetAsync("/api/employees/search?searchTerm=Developer&pageSize=50");

            // Assert
            stopwatch.Stop();
            response.EnsureSuccessStatusCode();
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(1500, "Search should respond within 1.5 seconds");
        }

        [Fact]
        public async Task GET_ActiveEmployees_WithLargeDataset_CompletesWithinReasonableTime()
        {
            // Arrange
            var stopwatch = Stopwatch.StartNew();

            // Act
            var response = await _client.GetAsync("/api/employees/active?pageSize=100");

            // Assert
            stopwatch.Stop();
            response.EnsureSuccessStatusCode();
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(2000, "Filtered query should respond within 2 seconds");
        }

        [Fact]
        public async Task GET_ActiveProducts_WithLargeDataset_CompletesWithinReasonableTime()
        {
            // Arrange
            var stopwatch = Stopwatch.StartNew();

            // Act
            var response = await _client.GetAsync("/api/products/active?pageSize=100");

            // Assert
            stopwatch.Stop();
            response.EnsureSuccessStatusCode();
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(2000, "Filtered query should respond within 2 seconds");
        }

        [Theory]
        [InlineData(10)]
        [InlineData(50)]
        [InlineData(100)]
        public async Task GET_Products_WithDifferentPageSizes_ScalesAppropriately(int pageSize)
        {
            // Arrange
            var stopwatch = Stopwatch.StartNew();

            // Act
            var response = await _client.GetAsync($"/api/products?pageSize={pageSize}");

            // Assert
            stopwatch.Stop();
            response.EnsureSuccessStatusCode();
            
            // Larger page sizes should still be reasonable but may take slightly longer
            var maxTime = pageSize <= 50 ? 1000 : 2000;
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(maxTime, 
                $"API should respond within {maxTime}ms for page size {pageSize}");
        }

        [Fact]
        public async Task Concurrent_GetRequests_HandleMultipleClientsEfficiently()
        {
            // Arrange
            var tasks = new List<Task<HttpResponseMessage>>();
            var stopwatch = Stopwatch.StartNew();

            // Act - Simulate 10 concurrent requests
            for (int i = 0; i < 10; i++)
            {
                tasks.Add(_client.GetAsync("/api/products?pageSize=20"));
                tasks.Add(_client.GetAsync("/api/customers?pageSize=20"));
                tasks.Add(_client.GetAsync("/api/employees?pageSize=20"));
            }

            var responses = await Task.WhenAll(tasks);

            // Assert
            stopwatch.Stop();
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(5000, 
                "30 concurrent requests should complete within 5 seconds");

            responses.Should().OnlyContain(r => r.IsSuccessStatusCode, 
                "All concurrent requests should succeed");
        }
    }
}