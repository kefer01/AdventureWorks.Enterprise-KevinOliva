namespace AdventureWorks.Enterprise.WebApp.Models;

/// <summary>
/// DTO for creating SalesOrderDetail
/// </summary>
public class SalesOrderDetailCreateDto
{
    public string? CarrierTrackingNumber { get; set; }
    public short OrderQty { get; set; }
    public int ProductId { get; set; }
    public int SpecialOfferId { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal UnitPriceDiscount { get; set; } = 0;
}

/// <summary>
/// Composite DTO for creating SalesOrder with header and details
/// </summary>
public class SalesOrderCompositeCreateDto
{
    public SalesOrderHeaderDto Header { get; set; } = new();
    public List<SalesOrderDetailCreateDto> Details { get; set; } = new();
}

/// <summary>
/// Basic customer info for dropdowns and searches
/// </summary>
public class CustomerBasicDto
{
    public int CustomerId { get; set; }
    public string? AccountNumber { get; set; }
    public int? TerritoryId { get; set; }
    public string? PersonFullName { get; set; }
}