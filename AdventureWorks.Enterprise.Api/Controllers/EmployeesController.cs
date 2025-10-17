using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Data.Entities;
using AdventureWorks.Enterprise.Api.Models;

namespace AdventureWorks.Enterprise.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly AdventureWorksDbContext _context;
        private readonly ILogger<EmployeesController> _logger;

        public EmployeesController(AdventureWorksDbContext context, ILogger<EmployeesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> SearchEmployees(
            [FromQuery] string searchTerm,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    return BadRequest("Search term is required");
                }

                pageSize = Math.Min(pageSize, 100);
                var skip = (page - 1) * pageSize;

                var query = _context.Employees
                    .Include(e => e.EmployeeDepartmentHistories)
                        .ThenInclude(edh => edh.Department)
                    .Where(e => e.LoginId.Contains(searchTerm) || 
                               e.JobTitle.Contains(searchTerm) || 
                               e.NationalIdNumber.Contains(searchTerm));

                var employees = await query
                    .Skip(skip)
                    .Take(pageSize)
                    .ToListAsync();

                var totalCount = await query.CountAsync();

                Response.Headers.Append("X-Total-Count", totalCount.ToString());
                
                var dtos = employees.Select(e => MapToDto(e)).ToList();
                _logger.LogInformation("Found {Count} employees matching search term: {SearchTerm}", dtos.Count, searchTerm);
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching employees with term: {SearchTerm}", searchTerm);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);
                var skip = (page - 1) * pageSize;

                var totalCount = await _context.Employees.CountAsync();

                var entities = await _context.Employees
                    .Include(e => e.EmployeeDepartmentHistories)
                        .ThenInclude(edh => edh.Department)
                    .OrderByDescending(e => e.BusinessEntityId)
                    .Skip(skip)
                    .Take(pageSize)
                    .ToListAsync();

                Response.Headers.Append("X-Total-Count", totalCount.ToString());
                Response.Headers.Append("X-Page", page.ToString());
                Response.Headers.Append("X-Page-Size", pageSize.ToString());

                var dtos = entities.Select(e => MapToDto(e)).ToList();
                _logger.LogInformation("Retrieved {Count} Employee entities (page {Page}) with department information", dtos.Count, page);
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving Employee entities");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeDto>> GetById(int id)
        {
            try
            {
                var entity = await _context.Employees
                    .Include(e => e.EmployeeDepartmentHistories)
                        .ThenInclude(edh => edh.Department)
                    .FirstOrDefaultAsync(e => e.BusinessEntityId == id);
                    
                if (entity == null)
                {
                    _logger.LogWarning("Employee with ID {Id} not found", id);
                    return NotFound();
                }

                var dto = MapToDto(entity);
                _logger.LogInformation("Retrieved Employee with ID {Id} with department information", id);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving Employee with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<ActionResult<EmployeeDto>> Create([FromBody] EmployeeCreateDto employeeCreate)
        {
            try
            {
                if (employeeCreate == null)
                {
                    return BadRequest("Employee data cannot be null");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Validar que el BusinessEntityId existe en la tabla Person
                var personExists = await _context.Persons.AnyAsync(p => p.BusinessEntityId == employeeCreate.BusinessEntityId);
                if (!personExists)
                {
                    return BadRequest($"Person with BusinessEntityId {employeeCreate.BusinessEntityId} does not exist. You must create a Person record first.");
                }

                // Validar que el BusinessEntityId no esté ya usado como Employee
                var existingEmployee = await _context.Employees
                    .FirstOrDefaultAsync(e => e.BusinessEntityId == employeeCreate.BusinessEntityId);

                if (existingEmployee != null)
                {
                    return BadRequest($"An employee with BusinessEntityId {employeeCreate.BusinessEntityId} already exists");
                }

                // Validar que el NationalIdNumber no exista
                var existingByNationalId = await _context.Employees
                    .FirstOrDefaultAsync(e => e.NationalIdNumber == employeeCreate.NationalIdNumber);

                if (existingByNationalId != null)
                {
                    return BadRequest($"An employee with National ID Number '{employeeCreate.NationalIdNumber}' already exists");
                }

                // Validar que el LoginId no exista
                var existingByLoginId = await _context.Employees
                    .FirstOrDefaultAsync(e => e.LoginId == employeeCreate.LoginId);

                if (existingByLoginId != null)
                {
                    return BadRequest($"An employee with Login ID '{employeeCreate.LoginId}' already exists");
                }

                // Validar fechas
                if (employeeCreate.BirthDate >= DateTime.Today)
                {
                    return BadRequest("Birth date must be in the past");
                }

                if (employeeCreate.HireDate > DateTime.Today)
                {
                    return BadRequest("Hire date cannot be in the future");
                }

                if (employeeCreate.BirthDate.AddYears(16) > employeeCreate.HireDate)
                {
                    return BadRequest("Employee must be at least 16 years old when hired");
                }

                var entity = new Employee
                {
                    BusinessEntityId = employeeCreate.BusinessEntityId, // Usar el BusinessEntityId proporcionado
                    NationalIdNumber = employeeCreate.NationalIdNumber,
                    LoginId = employeeCreate.LoginId,
                    JobTitle = employeeCreate.JobTitle,
                    BirthDate = employeeCreate.BirthDate,
                    MaritalStatus = employeeCreate.MaritalStatus,
                    Gender = employeeCreate.Gender,
                    HireDate = employeeCreate.HireDate,
                    SalariedFlag = employeeCreate.SalariedFlag,
                    VacationHours = employeeCreate.VacationHours,
                    SickLeaveHours = employeeCreate.SickLeaveHours,
                    CurrentFlag = employeeCreate.CurrentFlag,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.UtcNow
                };

                _context.Employees.Add(entity);
                await _context.SaveChangesAsync();

                var created = await _context.Employees
                    .Include(e => e.EmployeeDepartmentHistories)
                        .ThenInclude(edh => edh.Department)
                    .FirstOrDefaultAsync(e => e.BusinessEntityId == entity.BusinessEntityId);

                var dto = MapToDto(created!);
                _logger.LogInformation("Created new Employee with BusinessEntityId {BusinessEntityId} and Login {LoginId}", 
                    entity.BusinessEntityId, employeeCreate.LoginId);
                return CreatedAtAction(nameof(GetById), new { id = dto.BusinessEntityId }, dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating Employee");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("with-person")]
        public async Task<ActionResult<EmployeeDto>> CreateWithPerson([FromBody] EmployeeWithPersonCreateDto createRequest)
        {
            try
            {
                if (createRequest == null)
                {
                    return BadRequest("Employee and Person data cannot be null");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                using var transaction = await _context.Database.BeginTransactionAsync();

                try
                {
                    // Validar que el NationalIdNumber no exista
                    var existingByNationalId = await _context.Employees
                        .FirstOrDefaultAsync(e => e.NationalIdNumber == createRequest.NationalIdNumber);

                    if (existingByNationalId != null)
                    {
                        return BadRequest($"An employee with National ID Number '{createRequest.NationalIdNumber}' already exists");
                    }

                    var existingByLoginId = await _context.Employees
                        .FirstOrDefaultAsync(e => e.LoginId == createRequest.LoginId);

                    if (existingByLoginId != null)
                    {
                        return BadRequest($"An employee with Login ID '{createRequest.LoginId}' already exists");
                    }

                    // Validar fechas
                    if (createRequest.BirthDate >= DateTime.Today)
                    {
                        return BadRequest("Birth date must be in the past");
                    }

                    if (createRequest.HireDate > DateTime.Today)
                    {
                        return BadRequest("Hire date cannot be in the future");
                    }

                    if (createRequest.BirthDate.AddYears(16) > createRequest.HireDate)
                    {
                        return BadRequest("Employee must be at least 16 years old when hired");
                    }

                    // Primero crear un BusinessEntity para obtener el BusinessEntityId
                    var businessEntity = new BusinessEntity();
                    _context.BusinessEntities.Add(businessEntity);
                    await _context.SaveChangesAsync(); // Esto genera el BusinessEntityId

                    // Luego crear la Person usando el BusinessEntityId generado
                    var person = new Person
                    {
                        BusinessEntityId = businessEntity.BusinessEntityId, // Usar el ID generado
                        PersonType = createRequest.PersonType,
                        NameStyle = createRequest.NameStyle,
                        Title = createRequest.Title,
                        FirstName = createRequest.FirstName,
                        MiddleName = createRequest.MiddleName,
                        LastName = createRequest.LastName,
                        Suffix = createRequest.Suffix,
                        EmailPromotion = createRequest.EmailPromotion,
                        AdditionalContactInfo = createRequest.AdditionalContactInfo,
                        Demographics = createRequest.Demographics
                        // RowGuid y ModifiedDate se generan por la DB
                    };

                    _context.Persons.Add(person);
                    await _context.SaveChangesAsync();

                    // Ahora crear el Employee usando el BusinessEntityId generado
                    var employee = new Employee
                    {
                        BusinessEntityId = person.BusinessEntityId,
                        NationalIdNumber = createRequest.NationalIdNumber,
                        LoginId = createRequest.LoginId,
                        JobTitle = createRequest.JobTitle,
                        BirthDate = createRequest.BirthDate,
                        MaritalStatus = createRequest.MaritalStatus,
                        Gender = createRequest.Gender,
                        HireDate = createRequest.HireDate,
                        SalariedFlag = createRequest.SalariedFlag,
                        VacationHours = createRequest.VacationHours,
                        SickLeaveHours = createRequest.SickLeaveHours,
                        CurrentFlag = createRequest.CurrentFlag,
                        RowGuid = Guid.NewGuid(),
                        ModifiedDate = DateTime.UtcNow
                    };

                    _context.Employees.Add(employee);
                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();

                    var created = await _context.Employees
                        .Include(e => e.EmployeeDepartmentHistories)
                            .ThenInclude(edh => edh.Department)
                        .FirstOrDefaultAsync(e => e.BusinessEntityId == employee.BusinessEntityId);

                    var dto = MapToDto(created!);
                    _logger.LogInformation("Created new Person with BusinessEntityId {BusinessEntityId} and Employee with Login {LoginId}", 
                        person.BusinessEntityId, createRequest.LoginId);
                    
                    return CreatedAtAction(nameof(GetById), new { id = dto.BusinessEntityId }, dto);
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating Person and Employee together");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] EmployeeUpdateDto updatedEmployee)
        {
            try
            {
                if (updatedEmployee == null)
                {
                    return BadRequest("Employee data cannot be null");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingEmployee = await _context.Employees.FindAsync(id);
                if (existingEmployee == null)
                {
                    _logger.LogWarning("Employee with ID {Id} not found for update", id);
                    return NotFound();
                }

                // Validar NationalIdNumber único si se proporciona
                if (!string.IsNullOrWhiteSpace(updatedEmployee.NationalIdNumber))
                {
                    var duplicateNationalId = await _context.Employees
                        .FirstOrDefaultAsync(e => e.NationalIdNumber == updatedEmployee.NationalIdNumber && e.BusinessEntityId != id);

                    if (duplicateNationalId != null)
                    {
                        return BadRequest($"Another employee with National ID Number '{updatedEmployee.NationalIdNumber}' already exists");
                    }
                    existingEmployee.NationalIdNumber = updatedEmployee.NationalIdNumber;
                }

                // Validar LoginId único si se proporciona
                if (!string.IsNullOrWhiteSpace(updatedEmployee.LoginId))
                {
                    var duplicateLoginId = await _context.Employees
                        .FirstOrDefaultAsync(e => e.LoginId == updatedEmployee.LoginId && e.BusinessEntityId != id);

                    if (duplicateLoginId != null)
                    {
                        return BadRequest($"Another employee with Login ID '{updatedEmployee.LoginId}' already exists");
                    }
                    existingEmployee.LoginId = updatedEmployee.LoginId;
                }

                // Actualizar campos opcionales
                if (!string.IsNullOrWhiteSpace(updatedEmployee.JobTitle))
                    existingEmployee.JobTitle = updatedEmployee.JobTitle;

                if (!string.IsNullOrWhiteSpace(updatedEmployee.MaritalStatus))
                    existingEmployee.MaritalStatus = updatedEmployee.MaritalStatus;

                if (!string.IsNullOrWhiteSpace(updatedEmployee.Gender))
                    existingEmployee.Gender = updatedEmployee.Gender;

                if (updatedEmployee.SalariedFlag.HasValue)
                    existingEmployee.SalariedFlag = updatedEmployee.SalariedFlag.Value;

                if (updatedEmployee.VacationHours.HasValue)
                    existingEmployee.VacationHours = updatedEmployee.VacationHours.Value;

                if (updatedEmployee.SickLeaveHours.HasValue)
                    existingEmployee.SickLeaveHours = updatedEmployee.SickLeaveHours.Value;

                if (updatedEmployee.CurrentFlag.HasValue)
                    existingEmployee.CurrentFlag = updatedEmployee.CurrentFlag.Value;

                // Validar y actualizar fechas
                if (updatedEmployee.BirthDate.HasValue)
                {
                    if (updatedEmployee.BirthDate >= DateTime.Today)
                    {
                        return BadRequest("Birth date must be in the past");
                    }

                    if (updatedEmployee.BirthDate.Value.AddYears(16) > existingEmployee.HireDate)
                    {
                        return BadRequest("Employee must be at least 16 years old when hired");
                    }

                    existingEmployee.BirthDate = updatedEmployee.BirthDate.Value;
                }

                if (updatedEmployee.HireDate.HasValue)
                {
                    if (updatedEmployee.HireDate > DateTime.Today)
                    {
                        return BadRequest("Hire date cannot be in the future");
                    }

                    if (existingEmployee.BirthDate.AddYears(16) > updatedEmployee.HireDate)
                    {
                        return BadRequest("Employee must be at least 16 years old when hired");
                    }

                    existingEmployee.HireDate = updatedEmployee.HireDate.Value;
                }

                existingEmployee.ModifiedDate = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                _logger.LogInformation("Updated Employee with ID {Id}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating Employee with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var employee = await _context.Employees.FindAsync(id);
                if (employee == null)
                {
                    _logger.LogWarning("Employee with ID {Id} not found for deletion", id);
                    return NotFound();
                }

                // Verificar si el empleado tiene historial de departamentos activos
                var hasActiveDepartmentHistory = await _context.EmployeeDepartmentHistories
                    .AnyAsync(edh => edh.BusinessEntityId == id && edh.EndDate == null);

                if (hasActiveDepartmentHistory)
                {
                    return BadRequest("Cannot delete employee with active department assignments. Please end all department assignments first.");
                }

                // Verificar si el empleado es también un SalesPerson
                var isSalesPerson = await _context.SalesPersons
                    .AnyAsync(sp => sp.BusinessEntityId == id);

                if (isSalesPerson)
                {
                    return BadRequest("Cannot delete employee who is also a sales person. Please remove the sales person record first.");
                }

                // Verificar si hay órdenes de venta asociadas a este empleado (si es SalesPerson)
                var hasSalesOrders = await _context.SalesOrderHeaders
                    .AnyAsync(soh => soh.SalesPersonId == id);

                if (hasSalesOrders)
                {
                    return BadRequest("Cannot delete employee with associated sales orders.");
                }

                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Deleted Employee with ID {Id}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting Employee with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("by-department/{departmentId}")]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetEmployeesByDepartment(short departmentId)
        {
            try
            {
                var employees = await _context.Employees
                    .Include(e => e.EmployeeDepartmentHistories)
                        .ThenInclude(edh => edh.Department)
                    .Where(e => e.EmployeeDepartmentHistories.Any(edh => edh.DepartmentId == departmentId && edh.EndDate == null))
                    .ToListAsync();

                var dtos = employees.Select(e => MapToDto(e)).ToList();
                _logger.LogInformation("Found {Count} employees in department {DepartmentId}", dtos.Count, departmentId);
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving employees for department {DepartmentId}", departmentId);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetActiveEmployees([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);
                var skip = (page - 1) * pageSize;

                var query = _context.Employees
                    .Include(e => e.EmployeeDepartmentHistories)
                        .ThenInclude(edh => edh.Department)
                    .Where(e => e.CurrentFlag);

                var totalCount = await query.CountAsync();

                var entities = await query
                    .Skip(skip)
                    .Take(pageSize)
                    .ToListAsync();

                Response.Headers.Append("X-Total-Count", totalCount.ToString());
                Response.Headers.Append("X-Page", page.ToString());
                Response.Headers.Append("X-Page-Size", pageSize.ToString());

                var dtos = entities.Select(e => MapToDto(e)).ToList();
                _logger.LogInformation("Retrieved {Count} active employees (page {Page})", dtos.Count, page);
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving active employees");
                return StatusCode(500, "Internal server error");
            }
        }

        private static EmployeeDto MapToDto(Employee e)
        {
            var departmentHistory = e.EmployeeDepartmentHistories?
                .Select(edh => new EmployeeDepartmentHistoryDto
                {
                    BusinessEntityId = edh.BusinessEntityId,
                    StartDate = edh.StartDate,
                    DepartmentId = edh.DepartmentId,
                    ShiftId = edh.ShiftId,
                    EndDate = edh.EndDate,
                    ModifiedDate = edh.ModifiedDate,
                    DepartmentName = edh.Department?.Name,
                    DepartmentGroupName = edh.Department?.GroupName
                }).ToList() ?? new List<EmployeeDepartmentHistoryDto>();

            var departmentNames = e.EmployeeDepartmentHistories?
                .Where(edh => edh.Department != null)
                .Select(edh => edh.Department!.Name)
                .Distinct()
                .ToList() ?? new List<string>();

            return new EmployeeDto
            {
                BusinessEntityId = e.BusinessEntityId,
                NationalIdNumber = e.NationalIdNumber,
                LoginId = e.LoginId,
                OrganizationLevel = e.OrganizationLevel,
                JobTitle = e.JobTitle,
                BirthDate = e.BirthDate,
                MaritalStatus = e.MaritalStatus,
                Gender = e.Gender,
                HireDate = e.HireDate,
                SalariedFlag = e.SalariedFlag,
                VacationHours = e.VacationHours,
                SickLeaveHours = e.SickLeaveHours,
                CurrentFlag = e.CurrentFlag,
                RowGuid = e.RowGuid,
                ModifiedDate = e.ModifiedDate,
                DepartmentHistory = departmentHistory,
                DepartmentNames = departmentNames
            };
        }
    }
}