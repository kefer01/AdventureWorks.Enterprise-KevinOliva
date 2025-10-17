using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Data.Entities;
using AdventureWorks.Enterprise.Api.Models;

namespace AdventureWorks.Enterprise.Api.Controllers
{
    /// <summary>
    /// Controller for managing sales orders (sin BaseController)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class SalesOrdersController : ControllerBase
    {
        private readonly AdventureWorksDbContext _context;
        private readonly ILogger<SalesOrdersController> _logger;

        public SalesOrdersController(AdventureWorksDbContext context, ILogger<SalesOrdersController> logger)
        {
            _context = context;
            _logger = logger;
        }

        private static SalesOrderHeaderDto MapHeader(SalesOrderHeader h)
        {
            return new SalesOrderHeaderDto
            {
                SalesOrderId = h.SalesOrderId,
                RevisionNumber = h.RevisionNumber,
                OrderDate = h.OrderDate,
                DueDate = h.DueDate,
                ShipDate = h.ShipDate,
                Status = h.Status,
                OnlineOrderFlag = h.OnlineOrderFlag,
                SalesOrderNumber = h.SalesOrderNumber,
                PurchaseOrderNumber = h.PurchaseOrderNumber,
                AccountNumber = h.AccountNumber,
                CustomerId = h.CustomerId,
                SalesPersonId = h.SalesPersonId,
                TerritoryId = h.TerritoryId,
                BillToAddressId = h.BillToAddressId,
                ShipToAddressId = h.ShipToAddressId,
                ShipMethodId = h.ShipMethodId,
                CreditCardId = h.CreditCardId,
                CreditCardApprovalCode = h.CreditCardApprovalCode,
                CurrencyRateId = h.CurrencyRateId,
                SubTotal = h.SubTotal,
                TaxAmt = h.TaxAmt,
                Freight = h.Freight,
                TotalDue = h.TotalDue ?? (h.SubTotal + h.TaxAmt + h.Freight),
                Comment = h.Comment,
                RowGuid = h.RowGuid,
                ModifiedDate = h.ModifiedDate,
                CustomerAccountNumber = h.Customer?.AccountNumber
            };
        }

        private static SalesOrderDetailDto MapDetail(SalesOrderDetail d)
        {
            return new SalesOrderDetailDto
            {
                SalesOrderDetailId = d.SalesOrderDetailId,
                OrderQty = d.OrderQty,
                ProductId = d.ProductId,
                ProductName = d.Product?.Name,
                SpecialOfferId = d.SpecialOfferId,
                UnitPrice = d.UnitPrice,
                UnitPriceDiscount = d.UnitPriceDiscount,
                LineTotal = d.LineTotal
            };
        }

        /// <summary>
        /// Get all sales orders with pagination (includes customer basic info but not details for performance)
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SalesOrderCompositeDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] bool includeDetails = false)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);
                var skip = (page - 1) * pageSize;

                var baseQuery = _context.SalesOrderHeaders
                    .Include(o => o.Customer)
                        .ThenInclude(c => c.Person)
                    .OrderByDescending(o => o.OrderDate)
                    .AsNoTracking();

                var totalCount = await baseQuery.CountAsync();
                var orders = await baseQuery.Skip(skip).Take(pageSize)
                    .Select(o => new
                    {
                        Header = o,
                        Details = includeDetails ? o.SalesOrderDetails : null
                    })
                    .ToListAsync();

                Response.Headers.Add("X-Total-Count", totalCount.ToString());
                Response.Headers.Add("X-Page", page.ToString());
                Response.Headers.Add("X-Page-Size", pageSize.ToString());

                var result = new List<SalesOrderCompositeDto>();
                foreach (var o in orders)
                {
                    var headerDto = MapHeader(o.Header);
                    var customerDto = o.Header.Customer == null ? null : new CustomerBasicDto
                    {
                        CustomerId = o.Header.Customer.CustomerId,
                        AccountNumber = o.Header.Customer.AccountNumber,
                        TerritoryId = o.Header.Customer.TerritoryId,
                        PersonFullName = (o.Header.Customer.Person != null) ? o.Header.Customer.Person.FirstName + " " + o.Header.Customer.Person.LastName : null
                    };
                    var composite = new SalesOrderCompositeDto
                    {
                        Header = headerDto,
                        Customer = customerDto,
                        Details = includeDetails && o.Details != null ? o.Details.Select(MapDetail).ToList() : new List<SalesOrderDetailDto>()
                    };
                    result.Add(composite);
                }

                _logger.LogInformation("Retrieved {Count} sales orders (page {Page}) with includeDetails={IncludeDetails}", result.Count, page, includeDetails);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving sales orders");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get sales order by ID (with details and customer)
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<SalesOrderCompositeDto>> GetById(int id)
        {
            try
            {
                var order = await _context.SalesOrderHeaders
                    .Include(o => o.Customer).ThenInclude(c => c.Person)
                    .Include(o => o.SalesOrderDetails).ThenInclude(d => d.Product)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(o => o.SalesOrderId == id);
                if (order == null)
                {
                    _logger.LogWarning("SalesOrder with ID {Id} not found", id);
                    return NotFound();
                }
                var composite = new SalesOrderCompositeDto
                {
                    Header = MapHeader(order),
                    Customer = order.Customer == null ? null : new CustomerBasicDto
                    {
                        CustomerId = order.Customer.CustomerId,
                        AccountNumber = order.Customer.AccountNumber,
                        TerritoryId = order.Customer.TerritoryId,
                        PersonFullName = order.Customer.Person != null ? order.Customer.Person.FirstName + " " + order.Customer.Person.LastName : null
                    },
                    Details = order.SalesOrderDetails.Select(MapDetail).ToList()
                };
                return Ok(composite);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving sales order with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Search sales orders by number / purchase / account (includes customer basic info, optional details)
        /// </summary>
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<SalesOrderCompositeDto>>> Search(
            [FromQuery] string searchTerm,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] bool includeDetails = false)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                    return BadRequest("Search term is required");

                pageSize = Math.Min(pageSize, 100);
                var skip = (page - 1) * pageSize;

                var baseQuery = _context.SalesOrderHeaders
                    .Include(o => o.Customer).ThenInclude(c => c.Person)
                    .Where(o => (o.SalesOrderNumber != null && o.SalesOrderNumber.Contains(searchTerm)) ||
                                (o.PurchaseOrderNumber != null && o.PurchaseOrderNumber.Contains(searchTerm)) ||
                                (o.AccountNumber != null && o.AccountNumber.Contains(searchTerm)))
                    .OrderByDescending(o => o.OrderDate)
                    .AsNoTracking();

                var total = await baseQuery.CountAsync();
                var orders = await baseQuery.Skip(skip).Take(pageSize)
                    .Select(o => new { Header = o, Details = includeDetails ? o.SalesOrderDetails : null })
                    .ToListAsync();
                Response.Headers.Add("X-Total-Count", total.ToString());

                var result = orders.Select(o => new SalesOrderCompositeDto
                {
                    Header = MapHeader(o.Header),
                    Customer = o.Header.Customer == null ? null : new CustomerBasicDto
                    {
                        CustomerId = o.Header.Customer.CustomerId,
                        AccountNumber = o.Header.Customer.AccountNumber,
                        TerritoryId = o.Header.Customer.TerritoryId,
                        PersonFullName = (o.Header.Customer.Person != null) ? o.Header.Customer.Person.FirstName + " " + o.Header.Customer.Person.LastName : null
                    },
                    Details = includeDetails && o.Details != null ? o.Details.Select(MapDetail).ToList() : new List<SalesOrderDetailDto>()
                }).ToList();

                _logger.LogInformation("Found {Count} sales orders for search {Search}", result.Count, searchTerm);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching sales orders");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get sales orders by customer (includes customer basic info, optional details)
        /// </summary>
        [HttpGet("by-customer/{customerId}")]
        public async Task<ActionResult<IEnumerable<SalesOrderCompositeDto>>> GetByCustomer(int customerId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] bool includeDetails = false)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);
                var skip = (page - 1) * pageSize;

                var baseQuery = _context.SalesOrderHeaders
                    .Include(o => o.Customer).ThenInclude(c => c.Person)
                    .Where(o => o.CustomerId == customerId)
                    .OrderByDescending(o => o.OrderDate)
                    .AsNoTracking();

                var total = await baseQuery.CountAsync();
                var orders = await baseQuery.Skip(skip).Take(pageSize)
                    .Select(o => new { Header = o, Details = includeDetails ? o.SalesOrderDetails : null })
                    .ToListAsync();
                Response.Headers.Add("X-Total-Count", total.ToString());

                var result = orders.Select(o => new SalesOrderCompositeDto
                {
                    Header = MapHeader(o.Header),
                    Customer = o.Header.Customer == null ? null : new CustomerBasicDto
                    {
                        CustomerId = o.Header.Customer.CustomerId,
                        AccountNumber = o.Header.Customer.AccountNumber,
                        TerritoryId = o.Header.Customer.TerritoryId,
                        PersonFullName = (o.Header.Customer.Person != null) ? o.Header.Customer.Person.FirstName + " " + o.Header.Customer.Person.LastName : null
                    },
                    Details = includeDetails && o.Details != null ? o.Details.Select(MapDetail).ToList() : new List<SalesOrderDetailDto>()
                }).ToList();

                _logger.LogInformation("Found {Count} sales orders for customer {CustomerId}", result.Count, customerId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving sales orders for customer {CustomerId}", customerId);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Create sales order header (sin detalles)
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<SalesOrderHeaderDto>> Create([FromBody] SalesOrderHeaderDto dto)
        {
            try
            {
                if (dto == null) return BadRequest("Order data cannot be null");
                if (!ModelState.IsValid) return BadRequest(ModelState);

                var entity = new SalesOrderHeader
                {
                    RevisionNumber = dto.RevisionNumber,
                    OrderDate = dto.OrderDate == default ? DateTime.UtcNow : dto.OrderDate,
                    DueDate = dto.DueDate,
                    ShipDate = dto.ShipDate,
                    Status = dto.Status,
                    OnlineOrderFlag = dto.OnlineOrderFlag,
                    //SalesOrderNumber = dto.SalesOrderNumber,
                    PurchaseOrderNumber = dto.PurchaseOrderNumber,
                    AccountNumber = dto.AccountNumber,
                    CustomerId = dto.CustomerId,
                    SalesPersonId = dto.SalesPersonId,
                    TerritoryId = dto.TerritoryId,
                    BillToAddressId = dto.BillToAddressId,
                    ShipToAddressId = dto.ShipToAddressId,
                    ShipMethodId = dto.ShipMethodId,
                    CreditCardId = dto.CreditCardId,
                    CreditCardApprovalCode = dto.CreditCardApprovalCode,
                    CurrencyRateId = dto.CurrencyRateId,
                    SubTotal = dto.SubTotal,
                    TaxAmt = dto.TaxAmt,
                    Freight = dto.Freight,
                    //TotalDue = dto.TotalDue,
                    Comment = dto.Comment,
                    RowGuid = Guid.NewGuid(),
                    ModifiedDate = DateTime.UtcNow
                };

                _context.SalesOrderHeaders.Add(entity);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Created SalesOrderHeader {Id}", entity.SalesOrderId);
                return CreatedAtAction(nameof(GetById), new { id = entity.SalesOrderId }, MapHeader(entity));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating sales order header");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Update sales order header (solo campos enviados)
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SalesOrderHeaderDto dto)
        {
            try
            {
                var entity = await _context.SalesOrderHeaders.FindAsync(id);
                if (entity == null) return NotFound();

                // Actualizaciones condicionales
                if (dto.RevisionNumber != default) entity.RevisionNumber = dto.RevisionNumber;
                if (dto.OrderDate != default) entity.OrderDate = dto.OrderDate;
                if (dto.DueDate != default) entity.DueDate = dto.DueDate;
                if (dto.ShipDate.HasValue) entity.ShipDate = dto.ShipDate;
                if (dto.Status != default) entity.Status = dto.Status;
                entity.OnlineOrderFlag = dto.OnlineOrderFlag;
                if (!string.IsNullOrEmpty(dto.PurchaseOrderNumber)) entity.PurchaseOrderNumber = dto.PurchaseOrderNumber;
                if (!string.IsNullOrEmpty(dto.AccountNumber)) entity.AccountNumber = dto.AccountNumber;
                if (dto.CustomerId != default) entity.CustomerId = dto.CustomerId;
                if (dto.SalesPersonId.HasValue) entity.SalesPersonId = dto.SalesPersonId;
                if (dto.TerritoryId.HasValue) entity.TerritoryId = dto.TerritoryId;
                if (dto.BillToAddressId != default) entity.BillToAddressId = dto.BillToAddressId;
                if (dto.ShipToAddressId != default) entity.ShipToAddressId = dto.ShipToAddressId;
                if (dto.ShipMethodId != default) entity.ShipMethodId = dto.ShipMethodId;
                if (dto.CreditCardId.HasValue) entity.CreditCardId = dto.CreditCardId;
                if (!string.IsNullOrEmpty(dto.CreditCardApprovalCode)) entity.CreditCardApprovalCode = dto.CreditCardApprovalCode;
                if (dto.CurrencyRateId.HasValue) entity.CurrencyRateId = dto.CurrencyRateId;
                if (dto.SubTotal != default) entity.SubTotal = dto.SubTotal;
                if (dto.TaxAmt != default) entity.TaxAmt = dto.TaxAmt;
                if (dto.Freight != default) entity.Freight = dto.Freight;
                if (!string.IsNullOrEmpty(dto.Comment)) entity.Comment = dto.Comment;

                entity.ModifiedDate = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                _logger.LogInformation("Updated SalesOrderHeader {Id}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating sales order header {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Delete sales order header
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var entity = await _context.SalesOrderHeaders.FindAsync(id);
                if (entity == null) return NotFound();
                _context.SalesOrderHeaders.Remove(entity);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Deleted SalesOrderHeader {Id}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting sales order header {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Create sales order with header and details
        /// </summary>
        [HttpPost("with-details")]
        public async Task<ActionResult<SalesOrderCompositeDto>> CreateWithDetails([FromBody] SalesOrderCompositeCreateDto dto)
        {
            try
            {
                if (dto == null) return BadRequest("Order data cannot be null");
                if (!ModelState.IsValid) return BadRequest(ModelState);

                using var transaction = await _context.Database.BeginTransactionAsync();

                try
                {
                    // Crear header
                    var header = new SalesOrderHeader
                    {
                        RevisionNumber = dto.Header.RevisionNumber,
                        OrderDate = dto.Header.OrderDate == default ? DateTime.UtcNow : dto.Header.OrderDate,
                        DueDate = dto.Header.DueDate,
                        ShipDate = dto.Header.ShipDate,
                        Status = dto.Header.Status,
                        OnlineOrderFlag = dto.Header.OnlineOrderFlag,
                        PurchaseOrderNumber = dto.Header.PurchaseOrderNumber,
                        AccountNumber = dto.Header.AccountNumber,
                        CustomerId = dto.Header.CustomerId,
                        SalesPersonId = dto.Header.SalesPersonId,
                        TerritoryId = dto.Header.TerritoryId,
                        BillToAddressId = dto.Header.BillToAddressId,
                        ShipToAddressId = dto.Header.ShipToAddressId,
                        ShipMethodId = dto.Header.ShipMethodId,
                        CreditCardId = dto.Header.CreditCardId,
                        CreditCardApprovalCode = dto.Header.CreditCardApprovalCode,
                        CurrencyRateId = dto.Header.CurrencyRateId,
                        SubTotal = dto.Header.SubTotal,
                        TaxAmt = dto.Header.TaxAmt,
                        Freight = dto.Header.Freight,
                        Comment = dto.Header.Comment,
                        RowGuid = Guid.NewGuid(),
                        ModifiedDate = DateTime.UtcNow
                    };

                    _context.SalesOrderHeaders.Add(header);
                    await _context.SaveChangesAsync(); // Obtener SalesOrderId

                    // Crear detalles si se proporcionan
                    if (dto.Details?.Any() == true)
                    {
                        foreach (var detail in dto.Details)
                        {
                            var orderDetail = new SalesOrderDetail
                            {
                                SalesOrderId = header.SalesOrderId,
                                CarrierTrackingNumber = detail.CarrierTrackingNumber,
                                OrderQty = detail.OrderQty,
                                ProductId = detail.ProductId,
                                SpecialOfferId = detail.SpecialOfferId,
                                UnitPrice = detail.UnitPrice,
                                UnitPriceDiscount = detail.UnitPriceDiscount,
                                //LineTotal = detail.OrderQty * detail.UnitPrice * (1 - detail.UnitPriceDiscount),
                                RowGuid = Guid.NewGuid(),
                                ModifiedDate = DateTime.UtcNow
                            };

                            _context.SalesOrderDetails.Add(orderDetail);
                        }

                        await _context.SaveChangesAsync();
                    }

                    await transaction.CommitAsync();

                    // Obtener la orden completa creada
                    var created = await _context.SalesOrderHeaders
                        .Include(o => o.Customer).ThenInclude(c => c.Person)
                        .Include(o => o.SalesOrderDetails).ThenInclude(d => d.Product)
                        .AsNoTracking()
                        .FirstOrDefaultAsync(o => o.SalesOrderId == header.SalesOrderId);

                    var composite = new SalesOrderCompositeDto
                    {
                        Header = MapHeader(created!),
                        Customer = created!.Customer == null ? null : new CustomerBasicDto
                        {
                            CustomerId = created.Customer.CustomerId,
                            AccountNumber = created.Customer.AccountNumber,
                            TerritoryId = created.Customer.TerritoryId,
                            PersonFullName = created.Customer.Person != null ? created.Customer.Person.FirstName + " " + created.Customer.Person.LastName : null
                        },
                        Details = created.SalesOrderDetails.Select(MapDetail).ToList()
                    };
                    
                    _logger.LogInformation("Created SalesOrder with details {Id}", header.SalesOrderId);
                    return CreatedAtAction(nameof(GetById), new { id = header.SalesOrderId }, composite);
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating sales order with details");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Search customers for order creation
        /// </summary>
        [HttpGet("customers/search")]
        public async Task<ActionResult<IEnumerable<CustomerBasicDto>>> SearchCustomers([FromQuery] string term)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(term) || term.Length < 2)
                {
                    return BadRequest("Search term must be at least 2 characters");
                }

                var customers = await _context.Customers
                    .Include(c => c.Person)
                    .Where(c => c.Person != null && 
                           (c.Person.FirstName.Contains(term) || 
                            c.Person.LastName.Contains(term) ||
                            (c.AccountNumber != null && c.AccountNumber.Contains(term))))
                    .Take(20)
                    .AsNoTracking()
                    .Select(c => new CustomerBasicDto
                    {
                        CustomerId = c.CustomerId,
                        AccountNumber = c.AccountNumber,
                        TerritoryId = c.TerritoryId,
                        PersonFullName = c.Person != null ? c.Person.FirstName + " " + c.Person.LastName : null
                    })
                    .ToListAsync();

                _logger.LogInformation("Found {Count} customers for search term: {SearchTerm}", customers.Count, term);
                return Ok(customers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching customers for orders with term: {SearchTerm}", term);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}