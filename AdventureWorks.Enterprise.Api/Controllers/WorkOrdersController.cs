using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AdventureWorks.Enterprise.Api.Controllers.Base;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Data.Entities;

namespace AdventureWorks.Enterprise.Api.Controllers
{
    /// <summary>
    /// Controller for managing work orders
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class WorkOrdersController : BaseController<WorkOrder, int>
    {
        public WorkOrdersController(AdventureWorksDbContext context, ILogger<WorkOrdersController> logger)
            : base(context, logger)
        {
        }

        /// <summary>
        /// Get work orders by product ID
        /// </summary>
        /// <param name="productId">Product ID</param>
        /// <param name="page">Page number</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>List of work orders for product</returns>
        [HttpGet("by-product/{productId}")]
        public async Task<ActionResult<IEnumerable<WorkOrder>>> GetWorkOrdersByProduct(
            int productId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);
                var skip = (page - 1) * pageSize;

                var workOrders = await _context.WorkOrders
                    .Include(wo => wo.Product)
                    .Where(wo => wo.ProductId == productId)
                    .OrderByDescending(wo => wo.StartDate)
                    .Skip(skip)
                    .Take(pageSize)
                    .ToListAsync();

                var totalCount = await _context.WorkOrders
                    .CountAsync(wo => wo.ProductId == productId);

                Response.Headers.Add("X-Total-Count", totalCount.ToString());
                
                _logger.LogInformation("Found {Count} work orders for product {ProductId}", workOrders.Count, productId);
                return Ok(workOrders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving work orders for product {ProductId}", productId);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get active work orders (not completed)
        /// </summary>
        /// <param name="page">Page number</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>List of active work orders</returns>
        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<WorkOrder>>> GetActiveWorkOrders(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);
                var skip = (page - 1) * pageSize;

                var workOrders = await _context.WorkOrders
                    .Include(wo => wo.Product)
                    .Where(wo => wo.EndDate == null)
                    .OrderBy(wo => wo.DueDate)
                    .Skip(skip)
                    .Take(pageSize)
                    .ToListAsync();

                var totalCount = await _context.WorkOrders
                    .CountAsync(wo => wo.EndDate == null);

                Response.Headers.Add("X-Total-Count", totalCount.ToString());
                
                _logger.LogInformation("Retrieved {Count} active work orders", workOrders.Count);
                return Ok(workOrders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving active work orders");
                return StatusCode(500, "Internal server error");
            }
        }

        protected override async Task<WorkOrder?> GetEntityByIdAsync(int id)
        {
            return await _context.WorkOrders
                .Include(wo => wo.Product)
                .FirstOrDefaultAsync(wo => wo.WorkOrderId == id);
        }

        protected override IQueryable<WorkOrder> GetQueryable()
        {
            return _context.WorkOrders
                .Include(wo => wo.Product)
                .OrderByDescending(wo => wo.StartDate);
        }

        protected override int GetEntityId(WorkOrder entity)
        {
            return entity.WorkOrderId;
        }

        protected override void UpdateEntity(WorkOrder existingEntity, WorkOrder updatedEntity)
        {
            existingEntity.ProductId = updatedEntity.ProductId;
            existingEntity.OrderQty = updatedEntity.OrderQty;
            existingEntity.ScrappedQty = updatedEntity.ScrappedQty;
            existingEntity.StartDate = updatedEntity.StartDate;
            existingEntity.EndDate = updatedEntity.EndDate;
            existingEntity.DueDate = updatedEntity.DueDate;
            existingEntity.ScrapReasonId = updatedEntity.ScrapReasonId;
            existingEntity.ModifiedDate = DateTime.Now;
        }
    }
}