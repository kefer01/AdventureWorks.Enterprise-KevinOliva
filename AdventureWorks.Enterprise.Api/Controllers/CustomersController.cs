using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Data.Entities;
using AdventureWorks.Enterprise.Api.Models;

namespace AdventureWorks.Enterprise.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly AdventureWorksDbContext _context;
        private readonly ILogger<CustomersController> _logger;

        public CustomersController(AdventureWorksDbContext context, ILogger<CustomersController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<CustomerDto>>> SearchCustomers(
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

                var query = _context.Customers
                    .Include(c => c.Person)
                    .Where(c => c.AccountNumber != null && c.AccountNumber.Contains(searchTerm));

                var customers = await query
                    .Skip(skip)
                    .Take(pageSize)
                    .ToListAsync();

                var totalCount = await query.CountAsync();

                Response.Headers.Add("X-Total-Count", totalCount.ToString());
                
                var dtos = customers.Select(c => MapToDto(c)).ToList();
                _logger.LogInformation("Found {Count} customers matching search term: {SearchTerm}", dtos.Count, searchTerm);
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching customers with term: {SearchTerm}", searchTerm);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);
                var skip = (page - 1) * pageSize;

                var entities = await _context.Customers
                    .Include(c => c.Person)
                    .OrderByDescending(c => c.CustomerId)
                    .Skip(skip)
                    .Take(pageSize)
                    .ToListAsync();

                var totalCount = await _context.Customers.CountAsync();

                Response.Headers.Add("X-Total-Count", totalCount.ToString());
                Response.Headers.Add("X-Page", page.ToString());
                Response.Headers.Add("X-Page-Size", pageSize.ToString());

                var dtos = entities.Select(c => MapToDto(c)).ToList();
                _logger.LogInformation("Retrieved {Count} Customer entities (page {Page}) ordered DESC by CustomerId", dtos.Count, page);
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving Customer entities");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerDto>> GetById(int id)
        {
            try
            {
                var entity = await _context.Customers
                    .Include(c => c.Person)
                    .Include(c => c.SalesOrderHeaders)
                    .FirstOrDefaultAsync(c => c.CustomerId == id);
                if (entity == null)
                {
                    _logger.LogWarning("Customer with ID {Id} not found", id);
                    return NotFound();
                }

                var dto = MapToDto(entity);
                _logger.LogInformation("Retrieved Customer with ID {Id}", id);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving Customer with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<ActionResult<CustomerDto>> Create([FromBody] CustomerCreateDto customerCreate)
        {
            try
            {
                if (customerCreate == null)
                {
                    return BadRequest("Customer data cannot be null");
                }

                // Validar que PersonId existe si se proporciona
                if (customerCreate.PersonId.HasValue)
                {
                    var personExists = await _context.Persons.AnyAsync(p => p.BusinessEntityId == customerCreate.PersonId.Value);
                    if (!personExists)
                    {
                        return BadRequest($"Person with ID {customerCreate.PersonId.Value} does not exist");
                    }
                }

                var newCustomer = new Customer
                {
                    PersonId = customerCreate.PersonId,
                    StoreId = customerCreate.StoreId,
                    TerritoryId = customerCreate.TerritoryId,
                    // AccountNumber se omite porque es una columna calculada
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.UtcNow
                };

                _context.Customers.Add(newCustomer);
                await _context.SaveChangesAsync();

                // Obtener el cliente creado con las relaciones y el AccountNumber generado
                var created = await _context.Customers
                    .Include(c => c.Person)
                    .FirstOrDefaultAsync(c => c.CustomerId == newCustomer.CustomerId);

                var dto = MapToDto(created!);
                _logger.LogInformation("Created new Customer with ID {Id} and Account Number {AccountNumber}", 
                    newCustomer.CustomerId, created!.AccountNumber);
                return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating new Customer");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CustomerCreateDto updatedCustomer)
        {
            try
            {
                if (updatedCustomer == null)
                {
                    return BadRequest("Customer data cannot be null");
                }

                var existingCustomer = await _context.Customers.FindAsync(id);
                if (existingCustomer == null)
                {
                    _logger.LogWarning("Customer with ID {Id} not found for update", id);
                    return NotFound();
                }

                // Validar que PersonId existe si se proporciona
                if (updatedCustomer.PersonId.HasValue)
                {
                    var personExists = await _context.Persons.AnyAsync(p => p.BusinessEntityId == updatedCustomer.PersonId.Value);
                    if (!personExists)
                    {
                        return BadRequest($"Person with ID {updatedCustomer.PersonId.Value} does not exist");
                    }
                }

                // Actualizar solo los campos que se pueden modificar
                // AccountNumber se omite porque es una columna calculada
                existingCustomer.PersonId = updatedCustomer.PersonId;
                existingCustomer.StoreId = updatedCustomer.StoreId;
                existingCustomer.TerritoryId = updatedCustomer.TerritoryId;
                existingCustomer.ModifiedDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Updated Customer with ID {Id}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating Customer with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var customer = await _context.Customers.FindAsync(id);
                if (customer == null)
                {
                    _logger.LogWarning("Customer with ID {Id} not found for deletion", id);
                    return NotFound();
                }

                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Deleted Customer with ID {Id}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting Customer with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}/statistics")]
        public async Task<ActionResult<object>> GetCustomerStatistics(int id)
        {
            try
            {
                var customer = await _context.Customers.FindAsync(id);
                if (customer == null)
                {
                    return NotFound();
                }

                var orderCount = await _context.SalesOrderHeaders
                    .CountAsync(so => so.CustomerId == id);

                var totalSales = await _context.SalesOrderHeaders
                    .Where(so => so.CustomerId == id)
                    .SumAsync(so => so.SubTotal + so.TaxAmt + so.Freight);

                var lastOrderDate = await _context.SalesOrderHeaders
                    .Where(so => so.CustomerId == id)
                    .MaxAsync(so => (DateTime?)so.OrderDate);

                var statistics = new
                {
                    CustomerId = id,
                    AccountNumber = customer.AccountNumber,
                    OrderCount = orderCount,
                    TotalSales = totalSales,
                    LastOrderDate = lastOrderDate
                };

                _logger.LogInformation("Retrieved statistics for customer {CustomerId}", id);
                return Ok(statistics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving statistics for customer {CustomerId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Maps a Customer entity to CustomerDto
        /// </summary>
        /// <param name="c">Customer entity</param>
        /// <returns>CustomerDto</returns>
        private static CustomerDto MapToDto(Customer c)
        {
            return new CustomerDto
            {
                CustomerId = c.CustomerId,
                PersonId = c.PersonId,
                StoreId = c.StoreId,
                TerritoryId = c.TerritoryId,
                AccountNumber = c.AccountNumber,
                RowGuid = c.RowGuid,
                ModifiedDate = c.ModifiedDate,
                Person = c.Person == null ? null : new PersonDto
                {
                    BusinessEntityId = c.Person.BusinessEntityId,
                    FirstName = c.Person.FirstName,
                    MiddleName = c.Person.MiddleName,
                    LastName = c.Person.LastName
                }
            };
        }
    }
}