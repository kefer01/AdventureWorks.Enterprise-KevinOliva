using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AdventureWorks.Enterprise.Api.Controllers.Base;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Data.Entities;

namespace AdventureWorks.Enterprise.Api.Controllers
{
    /// <summary>
    /// Controller for managing product subcategories
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProductSubcategoriesController : BaseController<ProductSubcategory, int>
    {
        public ProductSubcategoriesController(AdventureWorksDbContext context, ILogger<ProductSubcategoriesController> logger)
            : base(context, logger)
        {
        }

        /// <summary>
        /// Search subcategories by name
        /// </summary>
        /// <param name="searchTerm">Search term</param>
        /// <returns>List of matching subcategories</returns>
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<ProductSubcategory>>> SearchSubcategories([FromQuery] string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    return BadRequest("Search term is required");
                }

                var subcategories = await _context.ProductSubcategories
                    .Where(ps => ps.Name.Contains(searchTerm))
                    .OrderBy(ps => ps.Name)
                    .ToListAsync();

                _logger.LogInformation("Found {Count} subcategories matching search term: {SearchTerm}", subcategories.Count, searchTerm);
                return Ok(subcategories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching subcategories with term: {SearchTerm}", searchTerm);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get subcategories by category ID
        /// </summary>
        /// <param name="categoryId">Category ID</param>
        /// <returns>List of subcategories in category</returns>
        [HttpGet("by-category/{categoryId}")]
        public async Task<ActionResult<IEnumerable<ProductSubcategory>>> GetSubcategoriesByCategory(int categoryId)
        {
            try
            {
                var subcategories = await _context.ProductSubcategories
                    .Where(ps => ps.ProductCategoryId == categoryId)
                    .OrderBy(ps => ps.Name)
                    .ToListAsync();

                _logger.LogInformation("Found {Count} subcategories in category {CategoryId}", subcategories.Count, categoryId);
                return Ok(subcategories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving subcategories for category {CategoryId}", categoryId);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get subcategory with product count
        /// </summary>
        /// <param name="id">Subcategory ID</param>
        /// <returns>Subcategory with statistics</returns>
        [HttpGet("{id}/statistics")]
        public async Task<ActionResult<object>> GetSubcategoryStatistics(int id)
        {
            try
            {
                var subcategory = await _context.ProductSubcategories.FindAsync(id);
                if (subcategory == null)
                {
                    return NotFound();
                }

                var productCount = await _context.Products
                    .CountAsync(p => p.ProductSubcategoryId == id);

                var activeProductCount = await _context.Products
                    .CountAsync(p => p.ProductSubcategoryId == id && 
                                   p.SellStartDate <= DateTime.Now &&
                                   (p.SellEndDate == null || p.SellEndDate > DateTime.Now) &&
                                   p.DiscontinuedDate == null);

                var statistics = new
                {
                    SubcategoryId = id,
                    SubcategoryName = subcategory.Name,
                    CategoryId = subcategory.ProductCategoryId,
                    TotalProducts = productCount,
                    ActiveProducts = activeProductCount
                };

                _logger.LogInformation("Retrieved statistics for subcategory {SubcategoryId}", id);
                return Ok(statistics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving statistics for subcategory {SubcategoryId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        protected override async Task<ProductSubcategory?> GetEntityByIdAsync(int id)
        {
            return await _context.ProductSubcategories
                .Include(ps => ps.Products)
                .FirstOrDefaultAsync(ps => ps.ProductSubcategoryId == id);
        }

        protected override IQueryable<ProductSubcategory> GetQueryable()
        {
            return _context.ProductSubcategories.OrderBy(ps => ps.Name);
        }

        protected override int GetEntityId(ProductSubcategory entity)
        {
            return entity.ProductSubcategoryId;
        }

        protected override void UpdateEntity(ProductSubcategory existingEntity, ProductSubcategory updatedEntity)
        {
            existingEntity.ProductCategoryId = updatedEntity.ProductCategoryId;
            existingEntity.Name = updatedEntity.Name;
            existingEntity.ModifiedDate = DateTime.Now;
        }
    }
}