using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Data.Entities;

namespace AdventureWorks.Enterprise.Api.Controllers
{
    /// <summary>
    /// Controller for managing product inventory
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProductInventoryController : ControllerBase
    {
        private readonly AdventureWorksDbContext _context;
        private readonly ILogger<ProductInventoryController> _logger;

        public ProductInventoryController(AdventureWorksDbContext context, ILogger<ProductInventoryController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Get inventory for all products
        /// </summary>
        /// <param name="page">Page number</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>List of product inventories</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductInventory>>> GetInventory(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);
                var skip = (page - 1) * pageSize;

                var inventories = await _context.ProductInventories
                    .Include(pi => pi.Product)
                    .Skip(skip)
                    .Take(pageSize)
                    .ToListAsync();

                var totalCount = await _context.ProductInventories.CountAsync();

                Response.Headers.Add("X-Total-Count", totalCount.ToString());
                Response.Headers.Add("X-Page", page.ToString());
                Response.Headers.Add("X-Page-Size", pageSize.ToString());

                _logger.LogInformation("Retrieved {Count} inventory records (page {Page})", inventories.Count, page);
                return Ok(inventories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving inventory records");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get inventory for a specific product
        /// </summary>
        /// <param name="productId">Product ID</param>
        /// <returns>List of inventory records for the product</returns>
        [HttpGet("by-product/{productId}")]
        public async Task<ActionResult<IEnumerable<ProductInventory>>> GetInventoryByProduct(int productId)
        {
            try
            {
                var inventories = await _context.ProductInventories
                    .Include(pi => pi.Product)
                    .Where(pi => pi.ProductId == productId)
                    .ToListAsync();

                _logger.LogInformation("Retrieved {Count} inventory records for product {ProductId}", inventories.Count, productId);
                return Ok(inventories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving inventory for product {ProductId}", productId);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get inventory summary for a product
        /// </summary>
        /// <param name="productId">Product ID</param>
        /// <returns>Inventory summary</returns>
        [HttpGet("summary/{productId}")]
        public async Task<ActionResult<object>> GetInventorySummary(int productId)
        {
            try
            {
                var product = await _context.Products.FindAsync(productId);
                if (product == null)
                {
                    return NotFound();
                }

                var inventoryData = await _context.ProductInventories
                    .Where(pi => pi.ProductId == productId)
                    .ToListAsync();

                if (!inventoryData.Any())
                {
                    return NotFound("No inventory data found for this product");
                }

                var summary = new
                {
                    ProductId = productId,
                    ProductName = product.Name,
                    ProductNumber = product.ProductNumber,
                    SafetyStockLevel = product.SafetyStockLevel,
                    ReorderPoint = product.ReorderPoint,
                    TotalQuantity = inventoryData.Sum(pi => pi.Quantity),
                    LocationCount = inventoryData.Count,
                    MinQuantityAtLocation = inventoryData.Min(pi => pi.Quantity),
                    MaxQuantityAtLocation = inventoryData.Max(pi => pi.Quantity),
                    AverageQuantityPerLocation = inventoryData.Average(pi => pi.Quantity),
                    Locations = inventoryData.Select(pi => new
                    {
                        LocationId = pi.LocationId,
                        Shelf = pi.Shelf,
                        Bin = pi.Bin,
                        Quantity = pi.Quantity
                    }).ToList()
                };

                _logger.LogInformation("Retrieved inventory summary for product {ProductId}", productId);
                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving inventory summary for product {ProductId}", productId);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Update inventory quantity for a product at a specific location
        /// </summary>
        /// <param name="productId">Product ID</param>
        /// <param name="locationId">Location ID</param>
        /// <param name="quantity">New quantity</param>
        /// <returns>Updated inventory record</returns>
        [HttpPut("{productId}/location/{locationId}")]
        public async Task<ActionResult<ProductInventory>> UpdateInventory(int productId, short locationId, [FromBody] UpdateInventoryRequest request)
        {
            try
            {
                if (request.Quantity < 0)
                {
                    return BadRequest("Quantity cannot be negative");
                }

                var inventory = await _context.ProductInventories
                    .FirstOrDefaultAsync(pi => pi.ProductId == productId && pi.LocationId == locationId);

                if (inventory == null)
                {
                    return NotFound("Inventory record not found for this product and location");
                }

                inventory.Quantity = request.Quantity;
                inventory.ModifiedDate = DateTime.Now;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Updated inventory for product {ProductId} at location {LocationId} to quantity {Quantity}", 
                    productId, locationId, request.Quantity);
                return Ok(inventory);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating inventory for product {ProductId} at location {LocationId}", productId, locationId);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get products with critical inventory levels
        /// </summary>
        /// <returns>List of products with critical inventory</returns>
        [HttpGet("critical")]
        public async Task<ActionResult<IEnumerable<object>>> GetCriticalInventory()
        {
            try
            {
                var criticalProducts = await _context.ProductInventories
                    .Include(pi => pi.Product)
                    .GroupBy(pi => new { pi.ProductId, pi.Product })
                    .Select(g => new
                    {
                        ProductId = g.Key.ProductId,
                        ProductName = g.Key.Product.Name,
                        ProductNumber = g.Key.Product.ProductNumber,
                        SafetyStockLevel = g.Key.Product.SafetyStockLevel,
                        ReorderPoint = g.Key.Product.ReorderPoint,
                        TotalQuantity = g.Sum(pi => pi.Quantity),
                        LocationCount = g.Count()
                    })
                    .Where(p => p.TotalQuantity <= p.SafetyStockLevel)
                    .OrderBy(p => p.TotalQuantity)
                    .ToListAsync();

                _logger.LogInformation("Retrieved {Count} products with critical inventory levels", criticalProducts.Count);
                return Ok(criticalProducts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving critical inventory products");
                return StatusCode(500, "Internal server error");
            }
        }
    }

    /// <summary>
    /// Request model for updating inventory
    /// </summary>
    public class UpdateInventoryRequest
    {
        public short Quantity { get; set; }
    }
}