using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AdventureWorks.Enterprise.Api.Data;

namespace AdventureWorks.Enterprise.Api.Controllers.Base
{
    /// <summary>
    /// Base controller with common CRUD operations
    /// </summary>
    /// <typeparam name="TEntity">Entity type</typeparam>
    /// <typeparam name="TKey">Primary key type</typeparam>
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseController<TEntity, TKey> : ControllerBase
        where TEntity : class
    {
        protected readonly AdventureWorksDbContext _context;
        protected readonly ILogger _logger;

        protected BaseController(AdventureWorksDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Get entity by ID
        /// </summary>
        /// <param name="id">Entity ID</param>
        /// <returns>Entity or NotFound</returns>
        protected abstract Task<TEntity?> GetEntityByIdAsync(TKey id);

        /// <summary>
        /// Get all entities with pagination
        /// </summary>
        /// <param name="page">Page number (default: 1)</param>
        /// <param name="pageSize">Page size (default: 10, max: 100)</param>
        /// <returns>Paginated list of entities</returns>
        [HttpGet]
        public virtual async Task<ActionResult<IEnumerable<TEntity>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100); // Limit page size to 100
                var skip = (page - 1) * pageSize;

                var entities = await GetQueryable()
                    .Skip(skip)
                    .Take(pageSize)
                    .ToListAsync();

                var totalCount = await GetQueryable().CountAsync();

                Response.Headers.Add("X-Total-Count", totalCount.ToString());
                Response.Headers.Add("X-Page", page.ToString());
                Response.Headers.Add("X-Page-Size", pageSize.ToString());

                _logger.LogInformation("Retrieved {Count} {EntityType} entities (page {Page})", entities.Count, typeof(TEntity).Name, page);
                return Ok(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving {EntityType} entities", typeof(TEntity).Name);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get entity by ID
        /// </summary>
        /// <param name="id">Entity ID</param>
        /// <returns>Entity</returns>
        [HttpGet("{id}")]
        public virtual async Task<ActionResult<TEntity>> GetById(TKey id)
        {
            try
            {
                var entity = await GetEntityByIdAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("{EntityType} with ID {Id} not found", typeof(TEntity).Name, id);
                    return NotFound();
                }

                _logger.LogInformation("Retrieved {EntityType} with ID {Id}", typeof(TEntity).Name, id);
                return Ok(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving {EntityType} with ID {Id}", typeof(TEntity).Name, id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Create new entity
        /// </summary>
        /// <param name="entity">Entity to create</param>
        /// <returns>Created entity</returns>
        [HttpPost]
        public virtual async Task<ActionResult<TEntity>> Create([FromBody] TEntity entity)
        {
            try
            {
                if (entity == null)
                {
                    return BadRequest("Entity cannot be null");
                }

                _context.Set<TEntity>().Add(entity);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Created new {EntityType}", typeof(TEntity).Name);
                return CreatedAtAction(nameof(GetById), new { id = GetEntityId(entity) }, entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating {EntityType}", typeof(TEntity).Name);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Update existing entity
        /// </summary>
        /// <param name="id">Entity ID</param>
        /// <param name="entity">Updated entity</param>
        /// <returns>NoContent or NotFound</returns>
        [HttpPut("{id}")]
        public virtual async Task<IActionResult> Update(TKey id, [FromBody] TEntity entity)
        {
            try
            {
                if (entity == null)
                {
                    return BadRequest("Entity cannot be null");
                }

                var existingEntity = await GetEntityByIdAsync(id);
                if (existingEntity == null)
                {
                    _logger.LogWarning("{EntityType} with ID {Id} not found for update", typeof(TEntity).Name, id);
                    return NotFound();
                }

                UpdateEntity(existingEntity, entity);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Updated {EntityType} with ID {Id}", typeof(TEntity).Name, id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating {EntityType} with ID {Id}", typeof(TEntity).Name, id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Delete entity by ID
        /// </summary>
        /// <param name="id">Entity ID</param>
        /// <returns>NoContent or NotFound</returns>
        [HttpDelete("{id}")]
        public virtual async Task<IActionResult> Delete(TKey id)
        {
            try
            {
                var entity = await GetEntityByIdAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("{EntityType} with ID {Id} not found for deletion", typeof(TEntity).Name, id);
                    return NotFound();
                }

                _context.Set<TEntity>().Remove(entity);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Deleted {EntityType} with ID {Id}", typeof(TEntity).Name, id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting {EntityType} with ID {Id}", typeof(TEntity).Name, id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get queryable for the entity
        /// </summary>
        /// <returns>IQueryable of entity</returns>
        protected abstract IQueryable<TEntity> GetQueryable();

        /// <summary>
        /// Get entity ID
        /// </summary>
        /// <param name="entity">Entity</param>
        /// <returns>Entity ID</returns>
        protected abstract TKey GetEntityId(TEntity entity);

        /// <summary>
        /// Update entity properties
        /// </summary>
        /// <param name="existingEntity">Existing entity</param>
        /// <param name="updatedEntity">Updated entity</param>
        protected abstract void UpdateEntity(TEntity existingEntity, TEntity updatedEntity);
    }
}