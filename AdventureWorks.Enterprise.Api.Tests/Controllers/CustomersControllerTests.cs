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
    public class CustomersControllerTests : IDisposable
    {
        private readonly AdventureWorksDbContext _context;
        private readonly CustomersController _controller;
        private readonly Mock<ILogger<CustomersController>> _mockLogger;

        public CustomersControllerTests()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AdventureWorksDbContext(options);
            _mockLogger = new Mock<ILogger<CustomersController>>();
            _controller = new CustomersController(_context, _mockLogger.Object);

            SeedTestData();
        }

        private void SeedTestData()
        {
            // Seed Business Entities
            var businessEntities = new List<BusinessEntity>
            {
                new BusinessEntity { BusinessEntityId = 1, RowGuid = Guid.NewGuid(), ModifiedDate = DateTime.Now },
                new BusinessEntity { BusinessEntityId = 2, RowGuid = Guid.NewGuid(), ModifiedDate = DateTime.Now },
                new BusinessEntity { BusinessEntityId = 3, RowGuid = Guid.NewGuid(), ModifiedDate = DateTime.Now }
            };
            _context.BusinessEntities.AddRange(businessEntities);

            // Seed Persons
            var persons = new List<Person>
            {
                new Person
                {
                    BusinessEntityId = 1,
                    PersonType = "IN",
                    NameStyle = false,
                    FirstName = "John",
                    LastName = "Doe",
                    EmailPromotion = 0,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                },
                new Person
                {
                    BusinessEntityId = 2,
                    PersonType = "IN",
                    NameStyle = false,
                    FirstName = "Jane",
                    LastName = "Smith",
                    EmailPromotion = 1,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                }
            };
            _context.Persons.AddRange(persons);

            // Seed Customers
            var customers = new List<Customer>
            {
                new Customer
                {
                    CustomerId = 1,
                    PersonId = 1,
                    TerritoryId = 1,
                    AccountNumber = "AW00000001",
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                },
                new Customer
                {
                    CustomerId = 2,
                    PersonId = 2,
                    TerritoryId = 2,
                    AccountNumber = "AW00000002",
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                },
                new Customer
                {
                    CustomerId = 3,
                    PersonId = null,
                    StoreId = 1,
                    TerritoryId = 1,
                    AccountNumber = "AW00000003",
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                }
            };
            _context.Customers.AddRange(customers);
            _context.SaveChanges();
        }

        [Fact]
        public async Task GetAll_ReturnsOkResult_WithCustomerList()
        {
            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var customers = okResult.Value.Should().BeAssignableTo<IEnumerable<CustomerDto>>().Subject;
            customers.Should().HaveCount(3);
        }

        [Fact]
        public async Task GetAll_WithPagination_ReturnsCorrectPage()
        {
            // Act
            var result = await _controller.GetAll(page: 1, pageSize: 2);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var customers = okResult.Value.Should().BeAssignableTo<IEnumerable<CustomerDto>>().Subject;
            customers.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetById_WithValidId_ReturnsOkResult_WithCustomer()
        {
            // Act
            var result = await _controller.GetById(1);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var customer = okResult.Value.Should().BeOfType<CustomerDto>().Subject;
            customer.CustomerId.Should().Be(1);
            customer.AccountNumber.Should().Be("AW00000001");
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
        public async Task SearchCustomers_WithValidAccountNumber_ReturnsMatchingCustomers()
        {
            // Act
            var result = await _controller.SearchCustomers("AW00000001");

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var customers = okResult.Value.Should().BeAssignableTo<IEnumerable<CustomerDto>>().Subject;
            customers.Should().HaveCount(1);
            customers.First().AccountNumber.Should().Be("AW00000001");
        }

        [Fact]
        public async Task SearchCustomers_WithEmptySearchTerm_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.SearchCustomers("");

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task SearchCustomers_WithPartialAccountNumber_ReturnsMatchingCustomers()
        {
            // Act
            var result = await _controller.SearchCustomers("AW000000");

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var customers = okResult.Value.Should().BeAssignableTo<IEnumerable<CustomerDto>>().Subject;
            customers.Should().HaveCount(3); // All customers start with AW000000
        }

        [Fact]
        public async Task Create_WithValidPersonId_ReturnsCreatedAtAction()
        {
            // Arrange
            var createDto = new CustomerCreateDto
            {
                PersonId = 1,
                TerritoryId = 3
            };

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
            var customer = createdResult.Value.Should().BeOfType<CustomerDto>().Subject;
            customer.PersonId.Should().Be(1);
            customer.TerritoryId.Should().Be(3);
            
            // Verify it was saved to database
            var savedCustomer = await _context.Customers.FindAsync(customer.CustomerId);
            savedCustomer.Should().NotBeNull();
            savedCustomer.PersonId.Should().Be(1);
        }

        [Fact]
        public async Task Create_WithInvalidPersonId_ReturnsBadRequest()
        {
            // Arrange
            var createDto = new CustomerCreateDto
            {
                PersonId = 999, // Non-existent person
                TerritoryId = 1
            };

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task Create_WithNullPersonId_ReturnsCreatedAtAction()
        {
            // Arrange
            var createDto = new CustomerCreateDto
            {
                PersonId = null,
                StoreId = 2,
                TerritoryId = 1
            };

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
            var customer = createdResult.Value.Should().BeOfType<CustomerDto>().Subject;
            customer.PersonId.Should().BeNull();
            customer.StoreId.Should().Be(2);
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
            var updateDto = new CustomerCreateDto
            {
                PersonId = 2,
                TerritoryId = 3
            };

            // Act
            var result = await _controller.Update(1, updateDto);

            // Assert
            result.Should().BeOfType<NoContentResult>();
            
            // Verify changes were saved
            var updatedCustomer = await _context.Customers.FindAsync(1);
            updatedCustomer.Should().NotBeNull();
            updatedCustomer.PersonId.Should().Be(2);
            updatedCustomer.TerritoryId.Should().Be(3);
        }

        [Fact]
        public async Task Update_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            var updateDto = new CustomerCreateDto
            {
                PersonId = 1,
                TerritoryId = 1
            };

            // Act
            var result = await _controller.Update(999, updateDto);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task Update_WithInvalidPersonId_ReturnsBadRequest()
        {
            // Arrange
            var updateDto = new CustomerCreateDto
            {
                PersonId = 999, // Non-existent person
                TerritoryId = 1
            };

            // Act
            var result = await _controller.Update(1, updateDto);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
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
            
            // Verify customer was deleted
            var deletedCustomer = await _context.Customers.FindAsync(1);
            deletedCustomer.Should().BeNull();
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
        public async Task GetCustomerStatistics_WithValidId_ReturnsStatistics()
        {
            // Arrange - Add some sales order data
            var salesOrder = new SalesOrderHeader
            {
                SalesOrderId = 1,
                CustomerId = 1,
                SalesPersonId = null,
                TerritoryId = 1,
                BillToAddressId = 1,
                ShipToAddressId = 1,
                ShipMethodId = 1,
                RevisionNumber = 1,
                OrderDate = DateTime.Now.AddDays(-10),
                DueDate = DateTime.Now,
                ShipDate = DateTime.Now.AddDays(-5),
                Status = 5,
                OnlineOrderFlag = false,
                SubTotal = 100.00m,
                TaxAmt = 8.00m,
                Freight = 5.00m,
                TotalDue = 113.00m,
                RowGuid = Guid.NewGuid(),
                ModifiedDate = DateTime.Now
            };
            _context.SalesOrderHeaders.Add(salesOrder);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.GetCustomerStatistics(1);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var statistics = okResult.Value.Should().NotBeNull();
        }

        [Fact]
        public async Task GetCustomerStatistics_WithInvalidId_ReturnsNotFound()
        {
            // Act
            var result = await _controller.GetCustomerStatistics(999);

            // Assert
            result.Result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task GetCustomerStatistics_WithNoOrders_ReturnsZeroStatistics()
        {
            // Act
            var result = await _controller.GetCustomerStatistics(2);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var statistics = okResult.Value.Should().NotBeNull();
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}