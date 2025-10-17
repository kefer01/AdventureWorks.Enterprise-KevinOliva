using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Data.Entities;
using AdventureWorks.Enterprise.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Enterprise.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonsController : ControllerBase
    {
        private readonly AdventureWorksDbContext _context;
        private readonly ILogger<PersonsController> _logger;

        public PersonsController(AdventureWorksDbContext context, ILogger<PersonsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/Persons
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Person2Dto>>> GetPersons()
        {
            try
            {
                var persons = await _context.Persons
                    .FromSqlRaw("EXEC sp_GetAllPersons_Oliva")
                    .ToListAsync();

                var personDtos = persons.Select(p => new Person2Dto
                {
                    BusinessEntityID = p.BusinessEntityId,
                    PersonType = p.PersonType,
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    EmailPromotion = p.EmailPromotion
                }).ToList();

                return Ok(personDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving persons");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/Persons/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Person2Dto>> GetPerson(int id)
        {
            try
            {
                var persons = await _context.Persons
                    .FromSqlRaw("EXEC sp_GetPersonByID_Oliva @p0", id)
                    .ToListAsync();

                var person = persons.Select(p => new Person2Dto
                {
                    BusinessEntityID = p.BusinessEntityId,
                    PersonType = p.PersonType,
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    EmailPromotion = p.EmailPromotion
                }).FirstOrDefault();

                if (person == null)
                {
                    _logger.LogWarning("Person with ID {Id} not found", id);
                    return NotFound();
                }
                
                return person;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving person with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/Persons/search?term=example
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Person2Dto>>> SearchPersons([FromQuery] string term)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(term))
                {
                    return BadRequest("Search term is required");
                }

                var persons = await _context.Persons
                    .FromSqlRaw("EXEC sp_GetPersonsBySearchText_Oliva @p0", term)
                    .ToListAsync();

                var personDtos = persons.Select(p => new Person2Dto
                {
                    BusinessEntityID = p.BusinessEntityId,
                    PersonType = p.PersonType,
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    EmailPromotion = p.EmailPromotion
                }).ToList();

                return personDtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching persons with term: {SearchTerm}", term);
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/Persons
        [HttpPost]
        public async Task<ActionResult<Person2Dto>> PostPerson([FromBody] PersonCreateDto personCreate)
        {
            try
            {
                if (personCreate == null)
                {
                    return BadRequest("Person data cannot be null");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Validar campos requeridos
                if (string.IsNullOrWhiteSpace(personCreate.FirstName))
                {
                    return BadRequest("FirstName is required");
                }

                if (string.IsNullOrWhiteSpace(personCreate.LastName))
                {
                    return BadRequest("LastName is required");
                }

                using var transaction = await _context.Database.BeginTransactionAsync();

                try
                {
                    // Paso 1: Crear primero un BusinessEntity para obtener el BusinessEntityId
                    var businessEntity = new BusinessEntity();
                    
                    _context.BusinessEntities.Add(businessEntity);
                    await _context.SaveChangesAsync(); // Esto genera el BusinessEntityId

                    // Paso 2: Crear la Person usando el BusinessEntityId generado
                    var person = new Person
                    {
                        BusinessEntityId = businessEntity.BusinessEntityId, // Usar el ID generado
                        PersonType = personCreate.PersonType ?? "IN", // Individual por defecto
                        NameStyle = personCreate.NameStyle,
                        Title = personCreate.Title,
                        FirstName = personCreate.FirstName,
                        MiddleName = personCreate.MiddleName,
                        LastName = personCreate.LastName,
                        Suffix = personCreate.Suffix,
                        EmailPromotion = personCreate.EmailPromotion,
                        AdditionalContactInfo = personCreate.AdditionalContactInfo,
                        Demographics = personCreate.Demographics
                        // RowGuid y ModifiedDate se generan por la DB
                    };

                    _context.Persons.Add(person);
                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();

                    // Crear el DTO de respuesta
                    var personDto = new Person2Dto
                    {
                        BusinessEntityID = person.BusinessEntityId,
                        PersonType = person.PersonType,
                        FirstName = person.FirstName,
                        LastName = person.LastName,
                        EmailPromotion = person.EmailPromotion
                    };

                    _logger.LogInformation("Created new BusinessEntity with ID {BusinessEntityId} and Person with name {FirstName} {LastName}", 
                        businessEntity.BusinessEntityId, person.FirstName, person.LastName);

                    return CreatedAtAction(nameof(GetPerson), new { id = person.BusinessEntityId }, personDto);
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating Person");
                return StatusCode(500, "Internal server error");
            }
        }

        // PUT: api/Persons/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPerson(int id, [FromBody] PersonUpdateDto personUpdate)
        {
            try
            {
                if (personUpdate == null)
                {
                    return BadRequest("Person data cannot be null");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingPerson = await _context.Persons.FindAsync(id);
                if (existingPerson == null)
                {
                    _logger.LogWarning("Person with ID {Id} not found for update", id);
                    return NotFound();
                }

                // Actualizar solo los campos permitidos
                if (!string.IsNullOrWhiteSpace(personUpdate.PersonType))
                    existingPerson.PersonType = personUpdate.PersonType;

                if (personUpdate.NameStyle.HasValue)
                    existingPerson.NameStyle = personUpdate.NameStyle.Value;

                if (!string.IsNullOrWhiteSpace(personUpdate.Title))
                    existingPerson.Title = personUpdate.Title;

                if (!string.IsNullOrWhiteSpace(personUpdate.FirstName))
                    existingPerson.FirstName = personUpdate.FirstName;

                if (!string.IsNullOrWhiteSpace(personUpdate.MiddleName))
                    existingPerson.MiddleName = personUpdate.MiddleName;

                if (!string.IsNullOrWhiteSpace(personUpdate.LastName))
                    existingPerson.LastName = personUpdate.LastName;

                if (!string.IsNullOrWhiteSpace(personUpdate.Suffix))
                    existingPerson.Suffix = personUpdate.Suffix;

                if (personUpdate.EmailPromotion.HasValue)
                    existingPerson.EmailPromotion = personUpdate.EmailPromotion.Value;

                if (!string.IsNullOrWhiteSpace(personUpdate.AdditionalContactInfo))
                    existingPerson.AdditionalContactInfo = personUpdate.AdditionalContactInfo;

                if (!string.IsNullOrWhiteSpace(personUpdate.Demographics))
                    existingPerson.Demographics = personUpdate.Demographics;

                existingPerson.ModifiedDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Updated Person with ID {Id}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating Person with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // DELETE: api/Persons/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePerson(int id)
        {
            try
            {
                var person = await _context.Persons.FindAsync(id);
                if (person == null)
                {
                    _logger.LogWarning("Person with ID {Id} not found for deletion", id);
                    return NotFound();
                }

                // Verificar si la persona tiene customers asociados
                var hasCustomers = await _context.Customers.AnyAsync(c => c.PersonId == id);
                if (hasCustomers)
                {
                    return BadRequest("Cannot delete person with associated customers");
                }

                // Verificar si la persona es empleado
                var isEmployee = await _context.Employees.AnyAsync(e => e.BusinessEntityId == id);
                if (isEmployee)
                {
                    return BadRequest("Cannot delete person who is an employee");
                }

                _context.Persons.Remove(person);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Deleted Person with ID {Id}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting Person with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        private bool PersonExists(int id)
        {
            return _context.Persons.Any(e => e.BusinessEntityId == id);
        }
    }
}
