using Microsoft.EntityFrameworkCore;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Data.Entities;

namespace AdventureWorks.Enterprise.Api.Tests.Helpers
{
    /// <summary>
    /// Helper class for setting up test data and database context
    /// </summary>
    public static class TestDataHelper
    {
        /// <summary>
        /// Creates an in-memory database context for testing
        /// </summary>
        /// <returns>AdventureWorksDbContext instance</returns>
        public static AdventureWorksDbContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new AdventureWorksDbContext(options);
        }

        /// <summary>
        /// Seeds common test data for all controllers
        /// </summary>
        /// <param name="context">Database context to seed</param>
        public static void SeedCommonTestData(AdventureWorksDbContext context)
        {
            SeedBusinessEntities(context);
            SeedPersons(context);
            SeedDepartments(context);
            SeedProductSubcategories(context);
            SeedProducts(context);
            SeedCustomers(context);
            SeedEmployees(context);
            SeedEmployeeDepartmentHistory(context);
            SeedSalesOrderHeaders(context);
            SeedProductInventory(context);

            context.SaveChanges();
        }

        private static void SeedBusinessEntities(AdventureWorksDbContext context)
        {
            var businessEntities = new List<BusinessEntity>
            {
                new BusinessEntity { BusinessEntityId = 1, RowGuid = Guid.NewGuid(), ModifiedDate = DateTime.Now },
                new BusinessEntity { BusinessEntityId = 2, RowGuid = Guid.NewGuid(), ModifiedDate = DateTime.Now },
                new BusinessEntity { BusinessEntityId = 3, RowGuid = Guid.NewGuid(), ModifiedDate = DateTime.Now },
                new BusinessEntity { BusinessEntityId = 4, RowGuid = Guid.NewGuid(), ModifiedDate = DateTime.Now },
                new BusinessEntity { BusinessEntityId = 5, RowGuid = Guid.NewGuid(), ModifiedDate = DateTime.Now }
            };
            context.BusinessEntities.AddRange(businessEntities);
        }

        private static void SeedPersons(AdventureWorksDbContext context)
        {
            var persons = new List<Person>
            {
                new Person
                {
                    BusinessEntityId = 1,
                    PersonType = "EM",
                    NameStyle = false,
                    FirstName = "John",
                    LastName = "Employee",
                    EmailPromotion = 0,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                },
                new Person
                {
                    BusinessEntityId = 2,
                    PersonType = "EM",
                    NameStyle = false,
                    FirstName = "Jane",
                    LastName = "Manager",
                    EmailPromotion = 1,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                },
                new Person
                {
                    BusinessEntityId = 3,
                    PersonType = "IN",
                    NameStyle = false,
                    FirstName = "Bob",
                    LastName = "Customer",
                    EmailPromotion = 0,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                },
                new Person
                {
                    BusinessEntityId = 4,
                    PersonType = "IN",
                    NameStyle = false,
                    FirstName = "Alice",
                    LastName = "Smith",
                    EmailPromotion = 1,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                },
                new Person
                {
                    BusinessEntityId = 5,
                    PersonType = "EM",
                    NameStyle = false,
                    FirstName = "Charlie",
                    LastName = "Worker",
                    EmailPromotion = 0,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                }
            };
            context.Persons.AddRange(persons);
        }

        private static void SeedDepartments(AdventureWorksDbContext context)
        {
            var departments = new List<Department>
            {
                new Department
                {
                    DepartmentId = 1,
                    Name = "Engineering",
                    GroupName = "Research and Development",
                    ModifiedDate = DateTime.Now
                },
                new Department
                {
                    DepartmentId = 2,
                    Name = "Sales",
                    GroupName = "Sales and Marketing",
                    ModifiedDate = DateTime.Now
                },
                new Department
                {
                    DepartmentId = 3,
                    Name = "Marketing",
                    GroupName = "Sales and Marketing",
                    ModifiedDate = DateTime.Now
                }
            };
            context.Departments.AddRange(departments);
        }

        private static void SeedProductSubcategories(AdventureWorksDbContext context)
        {
            var subcategories = new List<ProductSubcategory>
            {
                new ProductSubcategory
                {
                    ProductSubcategoryId = 1,
                    Name = "Mountain Bikes",
                    ProductCategoryId = 1,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                },
                new ProductSubcategory
                {
                    ProductSubcategoryId = 2,
                    Name = "Road Bikes",
                    ProductCategoryId = 1,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                }
            };
            context.ProductSubcategories.AddRange(subcategories);
        }

        private static void SeedProducts(AdventureWorksDbContext context)
        {
            var products = new List<Product>
            {
                new Product
                {
                    ProductId = 1,
                    Name = "Test Mountain Bike",
                    ProductNumber = "TMB-001",
                    MakeFlag = true,
                    FinishedGoodsFlag = true,
                    Color = "Red",
                    SafetyStockLevel = 100,
                    ReorderPoint = 75,
                    StandardCost = 500.00m,
                    ListPrice = 750.00m,
                    DaysToManufacture = 10,
                    ProductSubcategoryId = 1,
                    SellStartDate = DateTime.Now.AddDays(-30),
                    ModifiedDate = DateTime.Now,
                    RowGuid = Guid.NewGuid()
                },
                new Product
                {
                    ProductId = 2,
                    Name = "Test Road Bike",
                    ProductNumber = "TRB-001",
                    MakeFlag = true,
                    FinishedGoodsFlag = true,
                    Color = "Blue",
                    SafetyStockLevel = 50,
                    ReorderPoint = 25,
                    StandardCost = 800.00m,
                    ListPrice = 1200.00m,
                    DaysToManufacture = 15,
                    ProductSubcategoryId = 2,
                    SellStartDate = DateTime.Now.AddDays(-60),
                    SellEndDate = DateTime.Now.AddDays(30),
                    ModifiedDate = DateTime.Now,
                    RowGuid = Guid.NewGuid()
                }
            };
            context.Products.AddRange(products);
        }

        private static void SeedCustomers(AdventureWorksDbContext context)
        {
            var customers = new List<Customer>
            {
                new Customer
                {
                    CustomerId = 1,
                    PersonId = 3,
                    TerritoryId = 1,
                    AccountNumber = "AW00000001",
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                },
                new Customer
                {
                    CustomerId = 2,
                    PersonId = 4,
                    TerritoryId = 2,
                    AccountNumber = "AW00000002",
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                }
            };
            context.Customers.AddRange(customers);
        }

        private static void SeedEmployees(AdventureWorksDbContext context)
        {
            var employees = new List<Employee>
            {
                new Employee
                {
                    BusinessEntityId = 1,
                    NationalIdNumber = "112233445",
                    LoginId = @"adventure-works\john.employee",
                    JobTitle = "Software Engineer",
                    BirthDate = new DateTime(1985, 5, 15),
                    MaritalStatus = "S",
                    Gender = "M",
                    HireDate = new DateTime(2020, 1, 15),
                    SalariedFlag = true,
                    VacationHours = 80,
                    SickLeaveHours = 40,
                    CurrentFlag = true,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                },
                new Employee
                {
                    BusinessEntityId = 2,
                    NationalIdNumber = "223344556",
                    LoginId = @"adventure-works\jane.manager",
                    JobTitle = "Engineering Manager",
                    BirthDate = new DateTime(1980, 8, 22),
                    MaritalStatus = "M",
                    Gender = "F",
                    HireDate = new DateTime(2018, 3, 10),
                    SalariedFlag = true,
                    VacationHours = 120,
                    SickLeaveHours = 20,
                    CurrentFlag = true,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                }
            };
            context.Employees.AddRange(employees);
        }

        private static void SeedEmployeeDepartmentHistory(AdventureWorksDbContext context)
        {
            var departmentHistory = new List<EmployeeDepartmentHistory>
            {
                new EmployeeDepartmentHistory
                {
                    BusinessEntityId = 1,
                    DepartmentId = 1,
                    ShiftId = 1,
                    StartDate = new DateTime(2020, 1, 15),
                    EndDate = null,
                    ModifiedDate = DateTime.Now
                },
                new EmployeeDepartmentHistory
                {
                    BusinessEntityId = 2,
                    DepartmentId = 1,
                    ShiftId = 1,
                    StartDate = new DateTime(2018, 3, 10),
                    EndDate = null,
                    ModifiedDate = DateTime.Now
                }
            };
            context.EmployeeDepartmentHistories.AddRange(departmentHistory);
        }

        private static void SeedSalesOrderHeaders(AdventureWorksDbContext context)
        {
            var salesOrders = new List<SalesOrderHeader>
            {
                new SalesOrderHeader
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
                    SubTotal = 1000.00m,
                    TaxAmt = 80.00m,
                    Freight = 20.00m,
                    TotalDue = 1100.00m,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                }
            };
            context.SalesOrderHeaders.AddRange(salesOrders);
        }

        private static void SeedProductInventory(AdventureWorksDbContext context)
        {
            var inventory = new List<ProductInventory>
            {
                new ProductInventory
                {
                    ProductId = 1,
                    LocationId = 1,
                    Shelf = "A",
                    Bin = 1,
                    Quantity = 5, // Low inventory
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                },
                new ProductInventory
                {
                    ProductId = 2,
                    LocationId = 1,
                    Shelf = "B",
                    Bin = 2,
                    Quantity = 50,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                }
            };
            context.ProductInventories.AddRange(inventory);
        }
    }
}