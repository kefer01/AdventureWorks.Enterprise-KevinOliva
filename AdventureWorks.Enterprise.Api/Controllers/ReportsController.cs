using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using AdventureWorks.Enterprise.Api.Data;
using System.Data;

namespace AdventureWorks.Enterprise.Api.Controllers
{
    /// <summary>
    /// Controller for advanced reporting with stored procedures
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly AdventureWorksDbContext _context;
        private readonly ILogger<ReportsController> _logger;

        public ReportsController(AdventureWorksDbContext context, ILogger<ReportsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Get employees with longest tenure in their current department
        /// </summary>
        /// <returns>List of employees with tenure information</returns>
        [HttpGet("hr/longest-tenure-employees")]
        public async Task<ActionResult<IEnumerable<object>>> GetEmployeesWithLongestTenure()
        {
            try
            {
                var results = await _context.Database
                    .SqlQueryRaw<LongestTenureEmployee>("EXEC usp_GetEmployeesWithLongestTenureInCurrentDepartment")
                    .ToListAsync();

                _logger.LogInformation("Retrieved {Count} employees with longest tenure", results.Count);
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving employees with longest tenure");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get top 10 best selling products
        /// </summary>
        /// <param name="startDate">Start date (optional)</param>
        /// <param name="endDate">End date (optional)</param>
        /// <returns>List of top selling products</returns>
        [HttpGet("sales/top-selling-products")]
        public async Task<ActionResult<IEnumerable<object>>> GetTopSellingProducts(
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var startParam = startDate.HasValue ? new SqlParameter("@StartDate", startDate.Value) : new SqlParameter("@StartDate", DBNull.Value);
                var endParam = endDate.HasValue ? new SqlParameter("@EndDate", endDate.Value) : new SqlParameter("@EndDate", DBNull.Value);

                var results = await _context.Database
                    .SqlQueryRaw<TopSellingProduct>("EXEC usp_GetTop10BestSellingProducts @StartDate, @EndDate", startParam, endParam)
                    .ToListAsync();

                _logger.LogInformation("Retrieved {Count} top selling products", results.Count);
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving top selling products");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get products with low inventory
        /// </summary>
        /// <param name="threshold">Inventory threshold (default: 10)</param>
        /// <returns>List of products with low inventory</returns>
        [HttpGet("production/low-inventory-products")]
        public async Task<ActionResult<IEnumerable<object>>> GetLowInventoryProducts([FromQuery] int threshold = 10)
        {
            try
            {
                var thresholdParam = new SqlParameter("@InventoryThreshold", threshold);

                var results = await _context.Database
                    .SqlQueryRaw<LowInventoryProduct>("EXEC usp_GetLowInventoryProducts @InventoryThreshold", thresholdParam)
                    .ToListAsync();

                _logger.LogInformation("Retrieved {Count} products with low inventory (threshold: {Threshold})", results.Count, threshold);
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving low inventory products");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get sales performance by territory
        /// </summary>
        /// <param name="year">Year (optional, default: current year)</param>
        /// <returns>Sales performance data by territory</returns>
        [HttpGet("sales/performance-by-territory")]
        public async Task<ActionResult<IEnumerable<object>>> GetSalesPerformanceByTerritory([FromQuery] int? year = null)
        {
            try
            {
                var yearParam = year.HasValue ? new SqlParameter("@Year", year.Value) : new SqlParameter("@Year", DBNull.Value);

                var results = await _context.Database
                    .SqlQueryRaw<SalesPerformanceByTerritory>("EXEC usp_GetSalesPerformanceByTerritory @Year", yearParam)
                    .ToListAsync();

                _logger.LogInformation("Retrieved sales performance for {Count} territories", results.Count);
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving sales performance by territory");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get employee department history report
        /// </summary>
        /// <param name="businessEntityId">Business Entity ID (optional)</param>
        /// <returns>Employee department history</returns>
        [HttpGet("hr/employee-department-history")]
        public async Task<ActionResult<IEnumerable<object>>> GetEmployeeDepartmentHistoryReport([FromQuery] int? businessEntityId = null)
        {
            try
            {
                var entityIdParam = businessEntityId.HasValue ? 
                    new SqlParameter("@BusinessEntityID", businessEntityId.Value) : 
                    new SqlParameter("@BusinessEntityID", DBNull.Value);

                var results = await _context.Database
                    .SqlQueryRaw<EmployeeDepartmentHistoryReport>("EXEC usp_GetEmployeeDepartmentHistoryReport @BusinessEntityID", entityIdParam)
                    .ToListAsync();

                _logger.LogInformation("Retrieved department history for {Count} records", results.Count);
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving employee department history");
                return StatusCode(500, "Internal server error");
            }
        }
    }

    #region Report Model Classes
    public class LongestTenureEmployee
    {
        public int BusinessEntityID { get; set; }
        public string LoginID { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public string DepartmentGroup { get; set; } = string.Empty;
        public DateTime DepartmentStartDate { get; set; }
        public int DaysInCurrentDepartment { get; set; }
        public decimal YearsInCurrentDepartment { get; set; }
    }

    public class TopSellingProduct
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductNumber { get; set; } = string.Empty;
        public string? SubcategoryName { get; set; }
        public int TotalQuantitySold { get; set; }
        public int NumberOfOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AverageUnitPrice { get; set; }
        public DateTime FirstOrderDate { get; set; }
        public DateTime LastOrderDate { get; set; }
    }

    public class LowInventoryProduct
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductNumber { get; set; } = string.Empty;
        public string? SubcategoryName { get; set; }
        public short SafetyStockLevel { get; set; }
        public short ReorderPoint { get; set; }
        public int TotalInventory { get; set; }
        public int LocationCount { get; set; }
        public int MinLocationQuantity { get; set; }
        public int MaxLocationQuantity { get; set; }
        public decimal ListPrice { get; set; }
        public decimal StandardCost { get; set; }
        public string InventoryStatus { get; set; } = string.Empty;
        public string ProductStatus { get; set; } = string.Empty;
    }

    public class SalesPerformanceByTerritory
    {
        public int? TerritoryID { get; set; }
        public int OrderCount { get; set; }
        public int UniqueCustomers { get; set; }
        public decimal TotalSubTotal { get; set; }
        public decimal TotalTax { get; set; }
        public decimal TotalFreight { get; set; }
        public decimal TotalSales { get; set; }
        public decimal AverageOrderValue { get; set; }
    }

    public class EmployeeDepartmentHistoryReport
    {
        public int BusinessEntityID { get; set; }
        public string LoginID { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public string DepartmentGroup { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int DaysInDepartment { get; set; }
        public string Status { get; set; } = string.Empty;
    }
    #endregion
}