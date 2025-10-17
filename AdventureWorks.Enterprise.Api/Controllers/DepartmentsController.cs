using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Data.Entities;
using AdventureWorks.Enterprise.Api.Models;

namespace AdventureWorks.Enterprise.Api.Controllers
{
    /// <summary>
    /// Controller for managing departments
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentsController : ControllerBase
    {
        private readonly AdventureWorksDbContext _context;
        private readonly ILogger<DepartmentsController> _logger;

        public DepartmentsController(AdventureWorksDbContext context, ILogger<DepartmentsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Get all departments with pagination
        /// </summary>
        /// <param name="page">Page number (default: 1)</param>
        /// <param name="pageSize">Page size (default: 10, max: 100)</param>
        /// <returns>Paginated list of departments</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);
                var skip = (page - 1) * pageSize;

                var totalCount = await _context.Departments.CountAsync();

                var entities = await _context.Departments
                    .OrderByDescending(d => d.DepartmentId)
                    .Skip(skip)
                    .Take(pageSize)
                    .ToListAsync();

                Response.Headers.Add("X-Total-Count", totalCount.ToString());
                Response.Headers.Add("X-Page", page.ToString());
                Response.Headers.Add("X-Page-Size", pageSize.ToString());

                var dtos = entities.Select(d => MapToDto(d)).ToList();
                _logger.LogInformation("Retrieved {Count} Department entities (page {Page})", dtos.Count, page);
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving Department entities");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get department by ID
        /// </summary>
        /// <param name="id">Department ID</param>
        /// <returns>Department</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<DepartmentDto>> GetById(short id)
        {
            try
            {
                var entity = await _context.Departments
                    .Include(d => d.EmployeeDepartmentHistories)
                    .FirstOrDefaultAsync(d => d.DepartmentId == id);

                if (entity == null)
                {
                    _logger.LogWarning("Department with ID {Id} not found", id);
                    return NotFound();
                }

                var dto = MapToDto(entity);
                _logger.LogInformation("Retrieved Department with ID {Id}", id);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving Department with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Create new department
        /// </summary>
        /// <param name="departmentCreate">Department data to create</param>
        /// <returns>Created department</returns>
        [HttpPost]
        public async Task<ActionResult<DepartmentDto>> Create([FromBody] DepartmentCreateDto departmentCreate)
        {
            try
            {
                if (departmentCreate == null)
                {
                    return BadRequest("Department data cannot be null");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Verificar si ya existe un departamento con el mismo nombre
                var existingDepartment = await _context.Departments
                    .FirstOrDefaultAsync(d => d.Name.ToLower() == departmentCreate.Name.ToLower());

                if (existingDepartment != null)
                {
                    return BadRequest($"A department with the name '{departmentCreate.Name}' already exists");
                }

                var newDepartment = new Department
                {
                    Name = departmentCreate.Name,
                    GroupName = departmentCreate.GroupName,
                    ModifiedDate = DateTime.UtcNow
                };

                _context.Departments.Add(newDepartment);
                await _context.SaveChangesAsync();

                var dto = MapToDto(newDepartment);
                _logger.LogInformation("Created new Department with ID {Id} and Name {Name}", 
                    newDepartment.DepartmentId, newDepartment.Name);
                return CreatedAtAction(nameof(GetById), new { id = newDepartment.DepartmentId }, dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating new Department");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Update existing department
        /// </summary>
        /// <param name="id">Department ID</param>
        /// <param name="updatedDepartment">Updated department data</param>
        /// <returns>NoContent or NotFound</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(short id, [FromBody] DepartmentCreateDto updatedDepartment)
        {
            try
            {
                if (updatedDepartment == null)
                {
                    return BadRequest("Department data cannot be null");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingDepartment = await _context.Departments.FindAsync(id);
                if (existingDepartment == null)
                {
                    _logger.LogWarning("Department with ID {Id} not found for update", id);
                    return NotFound();
                }

                // Verificar si ya existe otro departamento con el mismo nombre
                var duplicateDepartment = await _context.Departments
                    .FirstOrDefaultAsync(d => d.Name.ToLower() == updatedDepartment.Name.ToLower() && d.DepartmentId != id);

                if (duplicateDepartment != null)
                {
                    return BadRequest($"Another department with the name '{updatedDepartment.Name}' already exists");
                }

                existingDepartment.Name = updatedDepartment.Name;
                existingDepartment.GroupName = updatedDepartment.GroupName;
                existingDepartment.ModifiedDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Updated Department with ID {Id}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating Department with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Delete department by ID
        /// </summary>
        /// <param name="id">Department ID</param>
        /// <returns>NoContent or NotFound</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(short id)
        {
            try
            {
                var department = await _context.Departments.FindAsync(id);
                if (department == null)
                {
                    _logger.LogWarning("Department with ID {Id} not found for deletion", id);
                    return NotFound();
                }

                // Verificar si el departamento tiene empleados activos
                var hasActiveEmployees = await _context.EmployeeDepartmentHistories
                    .AnyAsync(edh => edh.DepartmentId == id && edh.EndDate == null);

                if (hasActiveEmployees)
                {
                    return BadRequest("Cannot delete department with active employees. Please reassign employees first.");
                }

                _context.Departments.Remove(department);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Deleted Department with ID {Id}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting Department with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Search departments by name or group name
        /// </summary>
        /// <param name="searchTerm">Search term</param>
        /// <returns>List of matching departments</returns>
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<DepartmentDto>>> SearchDepartments([FromQuery] string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    return BadRequest("Search term is required");
                }

                var departments = await _context.Departments
                    .Where(d => d.Name.Contains(searchTerm) ||
                               d.GroupName.Contains(searchTerm))
                    .ToListAsync();

                var dtos = departments.Select(d => MapToDto(d)).ToList();
                _logger.LogInformation("Found {Count} departments matching search term: {SearchTerm}", dtos.Count, searchTerm);
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching departments with term: {SearchTerm}", searchTerm);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get departments by group name
        /// </summary>
        /// <param name="groupName">Group name</param>
        /// <returns>List of departments in group</returns>
        [HttpGet("by-group/{groupName}")]
        public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetDepartmentsByGroup(string groupName)
        {
            try
            {
                var departments = await _context.Departments
                    .Where(d => d.GroupName.ToLower().Contains(groupName.ToLower()))
                    .ToListAsync();

                var dtos = departments.Select(d => MapToDto(d)).ToList();
                _logger.LogInformation("Found {Count} departments in group: {GroupName}", dtos.Count, groupName);
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving departments for group: {GroupName}", groupName);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get department statistics
        /// </summary>
        /// <param name="id">Department ID</param>
        /// <returns>Department statistics</returns>
        [HttpGet("{id}/statistics")]
        public async Task<ActionResult<object>> GetDepartmentStatistics(short id)
        {
            try
            {
                var department = await _context.Departments.FindAsync(id);
                if (department == null)
                {
                    return NotFound();
                }

                var currentEmployeeCount = await _context.EmployeeDepartmentHistories
                    .CountAsync(edh => edh.DepartmentId == id && edh.EndDate == null);

                var totalEmployeeCount = await _context.EmployeeDepartmentHistories
                    .CountAsync(edh => edh.DepartmentId == id);

                var statistics = new
                {
                    DepartmentId = id,
                    DepartmentName = department.Name,
                    GroupName = department.GroupName,
                    CurrentEmployeeCount = currentEmployeeCount,
                    TotalEmployeeCount = totalEmployeeCount
                };

                _logger.LogInformation("Retrieved statistics for department {DepartmentId}", id);
                return Ok(statistics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving statistics for department {DepartmentId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Maps a Department entity to DepartmentDto
        /// </summary>
        /// <param name="d">Department entity</param>
        /// <returns>DepartmentDto</returns>
        private static DepartmentDto MapToDto(Department d)
        {
            return new DepartmentDto
            {
                DepartmentId = d.DepartmentId,
                Name = d.Name,
                GroupName = d.GroupName,
                ModifiedDate = d.ModifiedDate,
                CurrentEmployeeCount = d.EmployeeDepartmentHistories?.Count(edh => edh.EndDate == null),
                TotalEmployeeCount = d.EmployeeDepartmentHistories?.Count
            };
        }
    }
}