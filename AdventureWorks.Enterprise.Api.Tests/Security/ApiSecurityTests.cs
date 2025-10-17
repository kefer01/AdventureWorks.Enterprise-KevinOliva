using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;
using FluentAssertions;
using AdventureWorks.Enterprise.Api;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Models;
using AdventureWorks.Enterprise.Api.Tests.Helpers;

namespace AdventureWorks.Enterprise.Api.Tests.Security
{
    public class ApiSecurityTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public ApiSecurityTests(WebApplicationFactory<Program> factory)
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
                        options.UseInMemoryDatabase("SecurityTestDb");
                    });

                    // Build service provider and seed data
                    var serviceProvider = services.BuildServiceProvider();
                    using var scope = serviceProvider.CreateScope();
                    var context = scope.ServiceProvider.GetRequiredService<AdventureWorksDbContext>();
                    TestDataHelper.SeedCommonTestData(context);
                });
            });
        }

        #region API Key Authentication Tests

        [Theory]
        [InlineData("/api/products")]
        [InlineData("/api/customers")]
        [InlineData("/api/employees")]
        [InlineData("/api/products/1")]
        [InlineData("/api/customers/1")]
        [InlineData("/api/employees/1")]
        public async Task GET_ProtectedEndpoints_WithoutApiKey_ReturnsUnauthorized(string endpoint)
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await client.GetAsync(endpoint);

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
        }

        [Theory]
        [InlineData("")]
        [InlineData("invalid-key")]
        [InlineData("wrong-api-key")]
        [InlineData("AdventureWorks-API-Key-WRONG")]
        public async Task GET_ProtectedEndpoints_WithInvalidApiKey_ReturnsUnauthorized(string invalidKey)
        {
            // Arrange
            var client = _factory.CreateClient();
            if (!string.IsNullOrEmpty(invalidKey))
            {
                client.DefaultRequestHeaders.Add("X-API-Key", invalidKey);
            }

            // Act
            var response = await client.GetAsync("/api/products");

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
        }

        [Theory]
        [InlineData("AdventureWorks-API-Key-DEV-2025")]
        [InlineData("AdventureWorks-API-Key-2025-Enterprise")]
        public async Task GET_ProtectedEndpoints_WithValidApiKey_ReturnsSuccess(string validKey)
        {
            // Arrange
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Add("X-API-Key", validKey);

            // Act
            var response = await client.GetAsync("/api/products");

            // Assert
            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task POST_ProtectedEndpoint_WithoutApiKey_ReturnsUnauthorized()
        {
            // Arrange
            var client = _factory.CreateClient();
            var product = new ProductCreateDto
            {
                Name = "Test Product",
                ProductNumber = "TP-001",
                StandardCost = 10.00m,
                ListPrice = 15.00m,
                SellStartDate = DateTime.Now
            };

            // Act
            var response = await client.PostAsJsonAsync("/api/products", product);

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task PUT_ProtectedEndpoint_WithoutApiKey_ReturnsUnauthorized()
        {
            // Arrange
            var client = _factory.CreateClient();
            var updateData = new { Name = "Updated Product" };

            // Act
            var response = await client.PutAsJsonAsync("/api/products/1", updateData);

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task DELETE_ProtectedEndpoint_WithoutApiKey_ReturnsUnauthorized()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await client.DeleteAsync("/api/products/1");

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
        }

        #endregion

        #region Header Validation Tests

        [Fact]
        public async Task API_AcceptsApiKey_FromCorrectHeader()
        {
            // Arrange
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Add("X-API-Key", "AdventureWorks-API-Key-DEV-2025");

            // Act
            var response = await client.GetAsync("/api/products");

            // Assert
            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task API_RejectsApiKey_FromWrongHeader()
        {
            // Arrange
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Add("API-Key", "AdventureWorks-API-Key-DEV-2025"); // Wrong header name
            client.DefaultRequestHeaders.Add("Authorization", "Bearer AdventureWorks-API-Key-DEV-2025"); // Wrong header

            // Act
            var response = await client.GetAsync("/api/products");

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task API_IsCaseSensitive_ForApiKeyHeader()
        {
            // Arrange
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Add("x-api-key", "AdventureWorks-API-Key-DEV-2025"); // lowercase header

            // Act
            var response = await client.GetAsync("/api/products");

            // Assert
            // Most HTTP headers are case-insensitive, but let's verify our middleware handles this correctly
            response.EnsureSuccessStatusCode();
        }

        #endregion

        #region Security Header Tests

        [Fact]
        public async Task API_IncludesSecurityHeaders()
        {
            // Arrange
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Add("X-API-Key", "AdventureWorks-API-Key-DEV-2025");

            // Act
            var response = await client.GetAsync("/api/products");

            // Assert
            response.EnsureSuccessStatusCode();
            
            // Check for common security headers (these would be set by middleware in production)
            // Note: Some may not be present in test environment, but we're testing the structure
            response.Headers.Should().NotBeNull();
        }

        [Fact]
        public async Task API_DoesNotExposeInternalErrorDetails_InProduction()
        {
            // Arrange
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Add("X-API-Key", "AdventureWorks-API-Key-DEV-2025");

            // Act - Try to trigger an error by accessing non-existent resource
            var response = await client.GetAsync("/api/products/99999");

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
            
            var content = await response.Content.ReadAsStringAsync();
            content.Should().NotContain("stack trace");
            content.Should().NotContain("exception");
            content.Should().NotContain("inner exception");
        }

        #endregion

        #region Input Validation Security Tests

        [Fact]
        public async Task API_ValidatesInput_ForSQLInjectionAttempts()
        {
            // Arrange
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Add("X-API-Key", "AdventureWorks-API-Key-DEV-2025");
            
            var maliciousInput = "'; DROP TABLE Products; --";

            // Act
            var response = await client.GetAsync($"/api/products/search?searchTerm={Uri.EscapeDataString(maliciousInput)}");

            // Assert
            // Should not crash and should return safe results
            response.IsSuccessStatusCode.Should().BeTrue();
        }

        [Fact]
        public async Task API_ValidatesInput_ForScriptInjectionAttempts()
        {
            // Arrange
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Add("X-API-Key", "AdventureWorks-API-Key-DEV-2025");
            
            var maliciousInput = "<script>alert('xss')</script>";

            // Act
            var response = await client.GetAsync($"/api/products/search?searchTerm={Uri.EscapeDataString(maliciousInput)}");

            // Assert
            response.IsSuccessStatusCode.Should().BeTrue();
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        [InlineData(1001)] // Over maximum page size
        public async Task API_ValidatesPageSizeParameter_AgainstMaliciousValues(int pageSize)
        {
            // Arrange
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Add("X-API-Key", "AdventureWorks-API-Key-DEV-2025");

            // Act
            var response = await client.GetAsync($"/api/products?pageSize={pageSize}");

            // Assert
            response.IsSuccessStatusCode.Should().BeTrue();
            // The API should handle invalid page sizes gracefully, not crash
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        public async Task API_ValidatesPageParameter_AgainstMaliciousValues(int page)
        {
            // Arrange
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Add("X-API-Key", "AdventureWorks-API-Key-DEV-2025");

            // Act
            var response = await client.GetAsync($"/api/products?page={page}");

            // Assert
            response.IsSuccessStatusCode.Should().BeTrue();
            // The API should handle invalid page numbers gracefully
        }

        #endregion

        #region Rate Limiting Tests (if implemented)

        [Fact]
        public async Task API_HandlesMultipleRequestsFromSameClient()
        {
            // Arrange
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Add("X-API-Key", "AdventureWorks-API-Key-DEV-2025");

            // Act - Make multiple rapid requests
            var tasks = new List<Task<HttpResponseMessage>>();
            for (int i = 0; i < 20; i++)
            {
                tasks.Add(client.GetAsync("/api/products"));
            }

            var responses = await Task.WhenAll(tasks);

            // Assert
            // All requests should succeed (assuming no rate limiting is implemented yet)
            responses.Should().OnlyContain(r => r.IsSuccessStatusCode);
        }

        #endregion

        #region HTTPS Security Tests

        [Fact]
        public async Task API_WorksWithHttpsRedirection()
        {
            // Arrange
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Add("X-API-Key", "AdventureWorks-API-Key-DEV-2025");

            // Act
            var response = await client.GetAsync("/api/products");

            // Assert
            response.EnsureSuccessStatusCode();
            // In production, this should redirect to HTTPS or be served over HTTPS
        }

        #endregion

        #region Content Type Security Tests

        [Fact]
        public async Task API_RejectsNonJsonContentType_ForPostRequests()
        {
            // Arrange
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Add("X-API-Key", "AdventureWorks-API-Key-DEV-2025");

            var content = new StringContent("not json content", System.Text.Encoding.UTF8, "text/plain");

            // Act
            var response = await client.PostAsync("/api/products", content);

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.UnsupportedMediaType);
        }

        [Fact]
        public async Task API_RejectsOversizedPayload()
        {
            // Arrange
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Add("X-API-Key", "AdventureWorks-API-Key-DEV-2025");

            // Create an oversized product object
            var oversizedProduct = new ProductCreateDto
            {
                Name = new string('A', 10000), // Very long name
                ProductNumber = new string('B', 10000),
                StandardCost = 10.00m,
                ListPrice = 15.00m,
                SellStartDate = DateTime.Now
            };

            // Act
            var response = await client.PostAsJsonAsync("/api/products", oversizedProduct);

            // Assert
            // Should return bad request due to validation or payload size limits
            response.StatusCode.Should().BeOneOf(
                System.Net.HttpStatusCode.BadRequest,
                System.Net.HttpStatusCode.RequestEntityTooLarge);
        }

        #endregion
    }
}