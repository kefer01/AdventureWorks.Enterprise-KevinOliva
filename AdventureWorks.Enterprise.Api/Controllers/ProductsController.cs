using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Data.Entities;
using AdventureWorks.Enterprise.Api.Models;

namespace AdventureWorks.Enterprise.Api.Controllers
{
    /// <summary>
    /// Controller for managing products (independiente)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly AdventureWorksDbContext _context;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(AdventureWorksDbContext context, ILogger<ProductsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Get all products with pagination
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);
                var skip = (page - 1) * pageSize;

                var products = await _context.Products
                    .Include(p => p.ProductSubcategory)
                    .OrderByDescending(p => p.ProductId)
                    .Skip(skip)
                    .Take(pageSize)
                    .ToListAsync();

                var totalCount = await _context.Products.CountAsync();

                Response.Headers.Add("X-Total-Count", totalCount.ToString());
                Response.Headers.Add("X-Page", page.ToString());
                Response.Headers.Add("X-Page-Size", pageSize.ToString());

                var dtos = products.Select(p => MapToDto(p)).ToList();
                _logger.LogInformation("Retrieved {Count} products (page {Page})", dtos.Count, page);
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving products");
                return StatusCode(500, "Internal server error");
            }
        }

        private static ProductDto MapToDto(Product p)
        {
            return new ProductDto
            {
                ProductId = p.ProductId,
                Name = p.Name,
                ProductNumber = p.ProductNumber,
                MakeFlag = p.MakeFlag,
                FinishedGoodsFlag = p.FinishedGoodsFlag,
                Color = p.Color,
                SafetyStockLevel = p.SafetyStockLevel,
                ReorderPoint = p.ReorderPoint,
                StandardCost = p.StandardCost,
                ListPrice = p.ListPrice,
                Size = p.Size,
                Weight = p.Weight,
                DaysToManufacture = p.DaysToManufacture,
                ProductLine = p.ProductLine,
                Class = p.Class,
                Style = p.Style,
                ProductSubcategoryId = p.ProductSubcategoryId,
                ProductSubcategoryName = p.ProductSubcategory?.Name,
                SellStartDate = p.SellStartDate,
                SellEndDate = p.SellEndDate,
                DiscontinuedDate = p.DiscontinuedDate,
                ModifiedDate = p.ModifiedDate
            };
        }

        /// <summary>
        /// Get product by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetById(int id)
        {
            try
            {
                var product = await _context.Products
                    .Include(p => p.ProductSubcategory)
                    .Include(p => p.ProductInventories)
                    .FirstOrDefaultAsync(p => p.ProductId == id);
                if (product == null)
                {
                    _logger.LogWarning("Product with ID {Id} not found", id);
                    return NotFound();
                }
                _logger.LogInformation("Retrieved Product with ID {Id}", id);
                return Ok(MapToDto(product));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving Product with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Search products by name, product number, or color
        /// </summary>
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> SearchProducts(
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

                var query = _context.Products
                    .Include(p => p.ProductSubcategory)
                    .Where(p => p.Name.Contains(searchTerm) ||
                               p.ProductNumber.Contains(searchTerm) ||
                               (p.Color != null && p.Color.Contains(searchTerm)));

                var products = await query
                    .OrderBy(p => p.Name)
                    .Skip(skip)
                    .Take(pageSize)
                    .ToListAsync();

                var totalCount = await query.CountAsync();

                Response.Headers.Add("X-Total-Count", totalCount.ToString());
                var dtos = products.Select(p => MapToDto(p)).ToList();
                _logger.LogInformation("Found {Count} products matching search term: {SearchTerm}", dtos.Count, searchTerm);
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching products with term: {SearchTerm}", searchTerm);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get products by subcategory
        /// </summary>
        [HttpGet("by-subcategory/{subcategoryId}")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProductsBySubcategory(
            int subcategoryId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);
                var skip = (page - 1) * pageSize;

                var products = await _context.Products
                    .Include(p => p.ProductSubcategory)
                    .Where(p => p.ProductSubcategoryId == subcategoryId)
                    .OrderBy(p => p.Name)
                    .Skip(skip)
                    .Take(pageSize)
                    .ToListAsync();

                var totalCount = await _context.Products
                    .CountAsync(p => p.ProductSubcategoryId == subcategoryId);

                Response.Headers.Add("X-Total-Count", totalCount.ToString());
                var dtos = products.Select(p => MapToDto(p)).ToList();
                _logger.LogInformation("Found {Count} products in subcategory {SubcategoryId}", dtos.Count, subcategoryId);
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving products for subcategory {SubcategoryId}", subcategoryId);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get active products (currently being sold)
        /// </summary>
        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetActiveProducts(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);
                var skip = (page - 1) * pageSize;

                var currentDate = DateTime.Now;
                var products = await _context.Products
                    .Include(p => p.ProductSubcategory)
                    .Where(p => p.SellStartDate <= currentDate &&
                               (p.SellEndDate == null || p.SellEndDate > currentDate) &&
                               p.DiscontinuedDate == null)
                    .OrderBy(p => p.Name)
                    .Skip(skip)
                    .Take(pageSize)
                    .ToListAsync();

                var totalCount = await _context.Products
                    .CountAsync(p => p.SellStartDate <= currentDate &&
                                   (p.SellEndDate == null || p.SellEndDate > currentDate) &&
                                   p.DiscontinuedDate == null);

                Response.Headers.Add("X-Total-Count", totalCount.ToString());
                var dtos = products.Select(p => MapToDto(p)).ToList();
                _logger.LogInformation("Retrieved {Count} active products", dtos.Count);
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving active products");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get products with low inventory
        /// </summary>
        [HttpGet("low-inventory")]
        public async Task<ActionResult<IEnumerable<object>>> GetLowInventoryProducts([FromQuery] int threshold = 10)
        {
            try
            {
                var lowInventoryProducts = await _context.ProductInventories
                    .Include(pi => pi.Product)
                        .ThenInclude(p => p.ProductSubcategory)
                    .Where(pi => pi.Quantity < threshold)
                    .GroupBy(pi => pi.Product)
                    .Select(g => new
                    {
                        Product = g.Key,
                        TotalQuantity = g.Sum(pi => pi.Quantity),
                        LocationCount = g.Count()
                    })
                    .OrderBy(x => x.TotalQuantity)
                    .ToListAsync();

                _logger.LogInformation("Found {Count} products with inventory below {Threshold}", lowInventoryProducts.Count, threshold);
                return Ok(lowInventoryProducts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving low inventory products");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Create a new product
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Product>> Create([FromBody] ProductCreateDto dto)
        {
            try
            {
                if (dto == null)
                    return BadRequest("Product data cannot be null");
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var entity = new Product
                {
                    Name = dto.Name,
                    ProductNumber = dto.ProductNumber,
                    MakeFlag = dto.MakeFlag,
                    FinishedGoodsFlag = dto.FinishedGoodsFlag,
                    Color = dto.Color,
                    SafetyStockLevel = dto.SafetyStockLevel,
                    ReorderPoint = dto.ReorderPoint,
                    StandardCost = dto.StandardCost,
                    ListPrice = dto.ListPrice,
                    Size = dto.Size,
                    Weight = dto.Weight,
                    DaysToManufacture = dto.DaysToManufacture,
                    ProductLine = dto.ProductLine,
                    Class = dto.Class,
                    Style = dto.Style,
                    ProductSubcategoryId = dto.ProductSubcategoryId,
                    SellStartDate = dto.SellStartDate,
                    SellEndDate = dto.SellEndDate,
                    DiscontinuedDate = dto.DiscontinuedDate,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.UtcNow
                };

                _context.Products.Add(entity);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Created new Product with ID {Id}", entity.ProductId);
                return CreatedAtAction(nameof(GetById), new { id = entity.ProductId }, entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating Product");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Update an existing product (solo actualiza los campos enviados)
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductUpdateDto dto)
        {
            try
            {
                if (dto == null)
                    return BadRequest("Product data cannot be null");
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var entity = await _context.Products.FindAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("Product with ID {Id} not found for update", id);
                    return NotFound();
                }

                if (dto.Name != null)
                    entity.Name = dto.Name;
                if (dto.ProductNumber != null)
                    entity.ProductNumber = dto.ProductNumber;
                if (dto.MakeFlag.HasValue)
                    entity.MakeFlag = dto.MakeFlag.Value;
                if (dto.FinishedGoodsFlag.HasValue)
                    entity.FinishedGoodsFlag = dto.FinishedGoodsFlag.Value;
                if (dto.Color != null)
                    entity.Color = dto.Color;
                if (dto.SafetyStockLevel.HasValue)
                    entity.SafetyStockLevel = dto.SafetyStockLevel.Value;
                if (dto.ReorderPoint.HasValue)
                    entity.ReorderPoint = dto.ReorderPoint.Value;
                if (dto.StandardCost.HasValue)
                    entity.StandardCost = dto.StandardCost.Value;
                if (dto.ListPrice.HasValue)
                    entity.ListPrice = dto.ListPrice.Value;
                if (dto.Size != null)
                    entity.Size = dto.Size;
                if (dto.Weight.HasValue)
                    entity.Weight = dto.Weight.Value;
                if (dto.DaysToManufacture.HasValue)
                    entity.DaysToManufacture = dto.DaysToManufacture.Value;
                if (dto.ProductLine != null)
                    entity.ProductLine = dto.ProductLine;
                if (dto.Class != null)
                    entity.Class = dto.Class;
                if (dto.Style != null)
                    entity.Style = dto.Style;
                if (dto.ProductSubcategoryId.HasValue)
                    entity.ProductSubcategoryId = dto.ProductSubcategoryId.Value;
                if (dto.SellStartDate.HasValue)
                    entity.SellStartDate = dto.SellStartDate.Value;
                if (dto.SellEndDate.HasValue)
                    entity.SellEndDate = dto.SellEndDate.Value;
                if (dto.DiscontinuedDate.HasValue)
                    entity.DiscontinuedDate = dto.DiscontinuedDate.Value;

                entity.ModifiedDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Updated Product with ID {Id}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating Product with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Delete product by ID
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var entity = await _context.Products.FindAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("Product with ID {Id} not found for deletion", id);
                    return NotFound();
                }

                _context.Products.Remove(entity);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Deleted Product with ID {Id}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting Product with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}