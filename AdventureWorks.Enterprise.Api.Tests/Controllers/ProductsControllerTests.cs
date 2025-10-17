using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using FluentAssertions;
using AdventureWorks.Enterprise.Api.Controllers;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Data.Entities;
using AdventureWorks.Enterprise.Api.Models;

namespace AdventureWorks.Enterprise.Api.Tests.Controllers
{
    public class ProductsControllerTests : IDisposable
    {
        private readonly AdventureWorksDbContext _context;
        private readonly ProductsController _controller;
        private readonly Mock<ILogger<ProductsController>> _mockLogger;

        public ProductsControllerTests()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AdventureWorksDbContext(options);
            _mockLogger = new Mock<ILogger<ProductsController>>();
            _controller = new ProductsController(_context, _mockLogger.Object);

            SeedTestData();
        }

        private void SeedTestData()
        {
            var products = new List<Product>
            {
                new Product
                {
                    ProductId = 1,
                    Name = "Test Product 1",
                    ProductNumber = "TP-001",
                    MakeFlag = true,
                    FinishedGoodsFlag = true,
                    Color = "Red",
                    SafetyStockLevel = 100,
                    ReorderPoint = 75,
                    StandardCost = 10.00m,
                    ListPrice = 15.00m,
                    DaysToManufacture = 5,
                    SellStartDate = DateTime.Now.AddDays(-30),
                    ModifiedDate = DateTime.Now,
                    RowGuid = Guid.NewGuid()
                },
                new Product
                {
                    ProductId = 2,
                    Name = "Test Product 2",
                    ProductNumber = "TP-002",
                    MakeFlag = false,
                    FinishedGoodsFlag = true,
                    Color = "Blue",
                    SafetyStockLevel = 50,
                    ReorderPoint = 25,
                    StandardCost = 20.00m,
                    ListPrice = 30.00m,
                    DaysToManufacture = 3,
                    SellStartDate = DateTime.Now.AddDays(-60),
                    SellEndDate = DateTime.Now.AddDays(30),
                    ModifiedDate = DateTime.Now,
                    RowGuid = Guid.NewGuid()
                },
                new Product
                {
                    ProductId = 3,
                    Name = "Discontinued Product",
                    ProductNumber = "DP-001",
                    MakeFlag = true,
                    FinishedGoodsFlag = false,
                    Color = "Green",
                    SafetyStockLevel = 0,
                    ReorderPoint = 0,
                    StandardCost = 5.00m,
                    ListPrice = 8.00m,
                    DaysToManufacture = 1,
                    SellStartDate = DateTime.Now.AddDays(-90),
                    SellEndDate = DateTime.Now.AddDays(-10),
                    DiscontinuedDate = DateTime.Now.AddDays(-5),
                    ModifiedDate = DateTime.Now,
                    RowGuid = Guid.NewGuid()
                }
            };

            _context.Products.AddRange(products);
            _context.SaveChanges();
        }

        [Fact]
        public async Task GetAll_ReturnsOkResult_WithProductList()
        {
            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var products = okResult.Value.Should().BeAssignableTo<IEnumerable<ProductDto>>().Subject;
            products.Should().HaveCount(3);
        }

        [Fact]
        public async Task GetAll_WithPagination_ReturnsCorrectPage()
        {
            // Act
            var result = await _controller.GetAll(page: 1, pageSize: 2);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var products = okResult.Value.Should().BeAssignableTo<IEnumerable<ProductDto>>().Subject;
            products.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetById_WithValidId_ReturnsOkResult_WithProduct()
        {
            // Act
            var result = await _controller.GetById(1);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var product = okResult.Value.Should().BeOfType<ProductDto>().Subject;
            product.ProductId.Should().Be(1);
            product.Name.Should().Be("Test Product 1");
        }

        [Fact]
        public async Task GetById_WithInvalidId_ReturnsNotFound()
        {
            // Act
            var result = await _controller.GetById(999);

            // Assert
            result.Result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task SearchProducts_WithValidSearchTerm_ReturnsMatchingProducts()
        {
            // Act
            var result = await _controller.SearchProducts("Test Product");

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var products = okResult.Value.Should().BeAssignableTo<IEnumerable<ProductDto>>().Subject;
            products.Should().HaveCount(2);
        }

        [Fact]
        public async Task SearchProducts_WithEmptySearchTerm_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.SearchProducts("");

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task SearchProducts_WithColorFilter_ReturnsMatchingProducts()
        {
            // Act
            var result = await _controller.SearchProducts("Red");

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var products = okResult.Value.Should().BeAssignableTo<IEnumerable<ProductDto>>().Subject;
            products.Should().HaveCount(1);
            products.First().Color.Should().Be("Red");
        }

        [Fact]
        public async Task GetActiveProducts_ReturnsOnlyActiveProducts()
        {
            // Act
            var result = await _controller.GetActiveProducts();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var products = okResult.Value.Should().BeAssignableTo<IEnumerable<ProductDto>>().Subject;
            // Should return 2 products (the one without SellEndDate and the one with future SellEndDate)
            products.Should().HaveCount(2);
            products.Should().NotContain(p => p.DiscontinuedDate.HasValue);
        }

        [Fact]
        public async Task Create_WithValidData_ReturnsCreatedAtAction()
        {
            // Arrange
            var createDto = new ProductCreateDto
            {
                Name = "New Test Product",
                ProductNumber = "NTP-001",
                MakeFlag = true,
                FinishedGoodsFlag = true,
                Color = "Yellow",
                SafetyStockLevel = 80,
                ReorderPoint = 50,
                StandardCost = 12.00m,
                ListPrice = 18.00m,
                DaysToManufacture = 4,
                SellStartDate = DateTime.Now
            };

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
            var product = createdResult.Value.Should().BeOfType<Product>().Subject;
            product.Name.Should().Be("New Test Product");
            
            // Verify it was saved to database
            var savedProduct = await _context.Products.FindAsync(product.ProductId);
            savedProduct.Should().NotBeNull();
            savedProduct.Name.Should().Be("New Test Product");
        }

        [Fact]
        public async Task Create_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task Update_WithValidData_ReturnsNoContent()
        {
            // Arrange
            var updateDto = new ProductUpdateDto
            {
                Name = "Updated Product Name",
                Color = "Purple",
                ListPrice = 25.00m
            };

            // Act
            var result = await _controller.Update(1, updateDto);

            // Assert
            result.Should().BeOfType<NoContentResult>();
            
            // Verify changes were saved
            var updatedProduct = await _context.Products.FindAsync(1);
            updatedProduct.Should().NotBeNull();
            updatedProduct.Name.Should().Be("Updated Product Name");
            updatedProduct.Color.Should().Be("Purple");
            updatedProduct.ListPrice.Should().Be(25.00m);
        }

        [Fact]
        public async Task Update_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            var updateDto = new ProductUpdateDto
            {
                Name = "Updated Product Name"
            };

            // Act
            var result = await _controller.Update(999, updateDto);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task Update_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Update(1, null);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task Delete_WithValidId_ReturnsNoContent()
        {
            // Act
            var result = await _controller.Delete(1);

            // Assert
            result.Should().BeOfType<NoContentResult>();
            
            // Verify product was deleted
            var deletedProduct = await _context.Products.FindAsync(1);
            deletedProduct.Should().BeNull();
        }

        [Fact]
        public async Task Delete_WithInvalidId_ReturnsNotFound()
        {
            // Act
            var result = await _controller.Delete(999);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task GetProductsBySubcategory_WithValidSubcategoryId_ReturnsMatchingProducts()
        {
            // Arrange - Add products with subcategory
            var productWithSubcategory = new Product
            {
                ProductId = 10,
                Name = "Subcategory Product",
                ProductNumber = "SP-001",
                MakeFlag = true,
                FinishedGoodsFlag = true,
                SafetyStockLevel = 10,
                ReorderPoint = 5,
                StandardCost = 1.00m,
                ListPrice = 2.00m,
                DaysToManufacture = 1,
                SellStartDate = DateTime.Now,
                ProductSubcategoryId = 1,
                ModifiedDate = DateTime.Now,
                RowGuid = Guid.NewGuid()
            };
            _context.Products.Add(productWithSubcategory);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.GetProductsBySubcategory(1);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var products = okResult.Value.Should().BeAssignableTo<IEnumerable<ProductDto>>().Subject;
            products.Should().HaveCount(1);
            products.First().ProductSubcategoryId.Should().Be(1);
        }

        [Fact]
        public async Task GetLowInventoryProducts_WithDefaultThreshold_ReturnsCorrectProducts()
        {
            // Arrange - Add some inventory data
            var inventory = new ProductInventory
            {
                ProductId = 1,
                LocationId = 1,
                Shelf = "A",
                Bin = 1,
                Quantity = 5, // Below default threshold of 10
                RowGuid = Guid.NewGuid(),
                ModifiedDate = DateTime.Now
            };
            _context.ProductInventories.Add(inventory);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.GetLowInventoryProducts();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var lowInventoryProducts = okResult.Value.Should().BeAssignableTo<IEnumerable<object>>().Subject;
            lowInventoryProducts.Should().HaveCount(1);
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}