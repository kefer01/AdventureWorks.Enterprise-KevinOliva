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
                    PersonType = "EM",
                    NameStyle = false,
                    FirstName = "Bob",
                    LastName = "Worker",
                    EmailPromotion = 0,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                }
            };
            _context.Persons.AddRange(persons);

            // Seed Departments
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
                }
            };
            _context.Departments.AddRange(departments);

            // Seed Employees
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
                },
                new Employee
                {
                    BusinessEntityId = 3,
                    NationalIdNumber = "334455667",
                    LoginId = @"adventure-works\bob.worker",
                    JobTitle = "Sales Representative",
                    BirthDate = new DateTime(1990, 12, 5),
                    MaritalStatus = "S",
                    Gender = "M",
                    HireDate = new DateTime(2022, 6, 1),
                    SalariedFlag = false,
                    VacationHours = 40,
                    SickLeaveHours = 32,
                    CurrentFlag = false,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.Now
                }
            };
            _context.Employees.AddRange(employees);

            // Seed Employee Department History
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
                },
                new EmployeeDepartmentHistory
                {
                    BusinessEntityId = 3,
                    DepartmentId = 2,
                    ShiftId = 1,
                    StartDate = new DateTime(2022, 6, 1),
                    EndDate = new DateTime(2023, 12, 31),
                    ModifiedDate = DateTime.Now
                }
            };
            _context.EmployeeDepartmentHistories.AddRange(departmentHistory);

            _context.SaveChanges();
        }

        [Fact]
        public async Task GetAll_ReturnsOkResult_WithEmployeeList()
        {
            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var employees = okResult.Value.Should().BeAssignableTo<IEnumerable<EmployeeDto>>().Subject;
            employees.Should().HaveCount(3);
        }

        [Fact]
        public async Task GetAll_WithPagination_ReturnsCorrectPage()
        {
            // Act
            var result = await _controller.GetAll(page: 1, pageSize: 2);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var employees = okResult.Value.Should().BeAssignableTo<IEnumerable<EmployeeDto>>().Subject;
            employees.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetById_WithValidId_ReturnsOkResult_WithEmployee()
        {
            // Act
            var result = await _controller.GetById(1);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var employee = okResult.Value.Should().BeOfType<EmployeeDto>().Subject;
            employee.BusinessEntityId.Should().Be(1);
            employee.JobTitle.Should().Be("Software Engineer");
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
        public async Task SearchEmployees_WithValidLoginId_ReturnsMatchingEmployees()
        {
            // Act
            var result = await _controller.SearchEmployees("john.employee");

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var employees = okResult.Value.Should().BeAssignableTo<IEnumerable<EmployeeDto>>().Subject;
            employees.Should().HaveCount(1);
            employees.First().LoginId.Should().Contain("john.employee");
        }

        [Fact]
        public async Task SearchEmployees_WithJobTitle_ReturnsMatchingEmployees()
        {
            // Act
            var result = await _controller.SearchEmployees("Engineer");

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var employees = okResult.Value.Should().BeAssignableTo<IEnumerable<EmployeeDto>>().Subject;
            employees.Should().HaveCount(2); // Software Engineer and Engineering Manager
        }

        [Fact]
        public async Task SearchEmployees_WithNationalId_ReturnsMatchingEmployee()
        {
            // Act
            var result = await _controller.SearchEmployees("112233445");

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var employees = okResult.Value.Should().BeAssignableTo<IEnumerable<EmployeeDto>>().Subject;
            employees.Should().HaveCount(1);
            employees.First().NationalIdNumber.Should().Be("112233445");
        }

        [Fact]
        public async Task SearchEmployees_WithEmptySearchTerm_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.SearchEmployees("");

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task GetActiveEmployees_ReturnsOnlyActiveEmployees()
        {
            // Act
            var result = await _controller.GetActiveEmployees();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var employees = okResult.Value.Should().BeAssignableTo<IEnumerable<EmployeeDto>>().Subject;
            employees.Should().HaveCount(2); // Only employees with CurrentFlag = true
            employees.Should().OnlyContain(e => e.CurrentFlag);
        }

        [Fact]
        public async Task GetEmployeesByDepartment_WithValidDepartmentId_ReturnsMatchingEmployees()
        {
            // Act
            var result = await _controller.GetEmployeesByDepartment(1);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var employees = okResult.Value.Should().BeAssignableTo<IEnumerable<EmployeeDto>>().Subject;
            employees.Should().HaveCount(2); // Two employees in Engineering department
        }

        [Fact]
        public async Task Create_WithValidData_ReturnsCreatedAtAction()
        {
            // Arrange
            var createDto = new EmployeeCreateDto
            {
                BusinessEntityId = 1, // Existing person
                NationalIdNumber = "445566778",
                LoginId = @"adventure-works\new.employee",
                JobTitle = "Junior Developer",
                BirthDate = new DateTime(1995, 3, 15),
                MaritalStatus = "S",
                Gender = "F",
                HireDate = DateTime.Now,
                SalariedFlag = true,
                VacationHours = 40,
                SickLeaveHours = 24,
                CurrentFlag = true
            };

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
            var employee = createdResult.Value.Should().BeOfType<EmployeeDto>().Subject;
            employee.JobTitle.Should().Be("Junior Developer");
            
            // Verify it was saved to database
            var savedEmployee = await _context.Employees.FindAsync(employee.BusinessEntityId);
            savedEmployee.Should().NotBeNull();
            savedEmployee.JobTitle.Should().Be("Junior Developer");
        }

        [Fact]
        public async Task Create_WithNonExistentPersonId_ReturnsBadRequest()
        {
            // Arrange
            var createDto = new EmployeeCreateDto
            {
                BusinessEntityId = 999, // Non-existent person
                NationalIdNumber = "445566778",
                LoginId = @"adventure-works\new.employee",
                JobTitle = "Developer",
                BirthDate = new DateTime(1995, 3, 15),
                MaritalStatus = "S",
                Gender = "F",
                HireDate = DateTime.Now,
                SalariedFlag = true,
                VacationHours = 40,
                SickLeaveHours = 24,
                CurrentFlag = true
            };

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task Create_WithExistingBusinessEntityId_ReturnsBadRequest()
        {
            // Arrange
            var createDto = new EmployeeCreateDto
            {
                BusinessEntityId = 1, // Already exists as employee
                NationalIdNumber = "445566778",
                LoginId = @"adventure-works\another.employee",
                JobTitle = "Developer",
                BirthDate = new DateTime(1995, 3, 15),
                MaritalStatus = "S",
                Gender = "F",
                HireDate = DateTime.Now,
                SalariedFlag = true,
                VacationHours = 40,
                SickLeaveHours = 24,
                CurrentFlag = true
            };

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task Create_WithDuplicateNationalId_ReturnsBadRequest()
        {
            // Arrange
            var createDto = new EmployeeCreateDto
            {
                BusinessEntityId = 3, // Valid person
                NationalIdNumber = "112233445", // Duplicate national ID
                LoginId = @"adventure-works\another.employee",
                JobTitle = "Developer",
                BirthDate = new DateTime(1995, 3, 15),
                MaritalStatus = "S",
                Gender = "F",
                HireDate = DateTime.Now,
                SalariedFlag = true,
                VacationHours = 40,
                SickLeaveHours = 24,
                CurrentFlag = true
            };

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task Create_WithDuplicateLoginId_ReturnsBadRequest()
        {
            // Arrange
            var createDto = new EmployeeCreateDto
            {
                BusinessEntityId = 3, // Valid person
                NationalIdNumber = "445566778",
                LoginId = @"adventure-works\john.employee", // Duplicate login ID
                JobTitle = "Developer",
                BirthDate = new DateTime(1995, 3, 15),
                MaritalStatus = "S",
                Gender = "F",
                HireDate = DateTime.Now,
                SalariedFlag = true,
                VacationHours = 40,
                SickLeaveHours = 24,
                CurrentFlag = true
            };

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task Create_WithFutureBirthDate_ReturnsBadRequest()
        {
            // Arrange
            var createDto = new EmployeeCreateDto
            {
                BusinessEntityId = 3,
                NationalIdNumber = "445566778",
                LoginId = @"adventure-works\new.employee",
                JobTitle = "Developer",
                BirthDate = DateTime.Today.AddDays(1), // Future birth date
                MaritalStatus = "S",
                Gender = "F",
                HireDate = DateTime.Now,
                SalariedFlag = true,
                VacationHours = 40,
                SickLeaveHours = 24,
                CurrentFlag = true
            };

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task Create_WithFutureHireDate_ReturnsBadRequest()
        {
            // Arrange
            var createDto = new EmployeeCreateDto
            {
                BusinessEntityId = 3,
                NationalIdNumber = "445566778",
                LoginId = @"adventure-works\new.employee",
                JobTitle = "Developer",
                BirthDate = new DateTime(1995, 3, 15),
                MaritalStatus = "S",
                Gender = "F",
                HireDate = DateTime.Today.AddDays(1), // Future hire date
                SalariedFlag = true,
                VacationHours = 40,
                SickLeaveHours = 24,
                CurrentFlag = true
            };

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task Create_WithUnderageEmployee_ReturnsBadRequest()
        {
            // Arrange
            var createDto = new EmployeeCreateDto
            {
                BusinessEntityId = 3,
                NationalIdNumber = "445566778",
                LoginId = @"adventure-works\new.employee",
                JobTitle = "Developer",
                BirthDate = DateTime.Today.AddYears(-15), // Too young
                MaritalStatus = "S",
                Gender = "F",
                HireDate = DateTime.Now,
                SalariedFlag = true,
                VacationHours = 40,
                SickLeaveHours = 24,
                CurrentFlag = true
            };

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task CreateWithPerson_WithValidData_ReturnsCreatedAtAction()
        {
            // Arrange
            var createDto = new EmployeeWithPersonCreateDto
            {
                PersonType = "EM",
                NameStyle = false,
                FirstName = "Alice",
                LastName = "Developer",
                EmailPromotion = 0,
                NationalIdNumber = "556677889",
                LoginId = @"adventure-works\alice.developer",
                JobTitle = "Senior Developer",
                BirthDate = new DateTime(1988, 7, 20),
                MaritalStatus = "M",
                Gender = "F",
                HireDate = DateTime.Now,
                SalariedFlag = true,
                VacationHours = 80,
                SickLeaveHours = 40,
                CurrentFlag = true
            };

            // Act
            var result = await _controller.CreateWithPerson(createDto);

            // Assert
            var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
            var employee = createdResult.Value.Should().BeOfType<EmployeeDto>().Subject;
            employee.JobTitle.Should().Be("Senior Developer");
            
            // Verify both person and employee were created
            var savedEmployee = await _context.Employees.FindAsync(employee.BusinessEntityId);
            savedEmployee.Should().NotBeNull();
            var savedPerson = await _context.Persons.FindAsync(employee.BusinessEntityId);
            savedPerson.Should().NotBeNull();
            savedPerson.FirstName.Should().Be("Alice");
        }

        [Fact]
        public async Task Update_WithValidData_ReturnsNoContent()
        {
            // Arrange
            var updateDto = new EmployeeUpdateDto
            {
                JobTitle = "Senior Software Engineer",
                VacationHours = 120
            };

            // Act
            var result = await _controller.Update(1, updateDto);

            // Assert
            result.Should().BeOfType<NoContentResult>();
            
            // Verify changes were saved
            var updatedEmployee = await _context.Employees.FindAsync(1);
            updatedEmployee.Should().NotBeNull();
            updatedEmployee.JobTitle.Should().Be("Senior Software Engineer");
            updatedEmployee.VacationHours.Should().Be(120);
        }

        [Fact]
        public async Task Update_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            var updateDto = new EmployeeUpdateDto
            {
                JobTitle = "Updated Title"
            };

            // Act
            var result = await _controller.Update(999, updateDto);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task Delete_WithValidId_ReturnsNoContent()
        {
            // Act
            var result = await _controller.Delete(3); // Employee without active department

            // Assert
            result.Should().BeOfType<NoContentResult>();
            
            // Verify employee was deleted
            var deletedEmployee = await _context.Employees.FindAsync(3);
            deletedEmployee.Should().BeNull();
        }

        [Fact]
        public async Task Delete_WithActiveEmployee_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Delete(1); // Employee with active department

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task Delete_WithInvalidId_ReturnsNotFound()
        {
            // Act
            var result = await _controller.Delete(999);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}