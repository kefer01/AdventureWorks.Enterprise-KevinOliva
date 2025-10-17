namespace AdventureWorks.Enterprise.WebApp.Models;

/// <summary>
/// Composite DTO for sales order including header, customer and details
/// </summary>
public class SalesOrderCompositeDto
{
    public SalesOrderHeaderDto Header { get; set; } = new();
    public CustomerBasicDto? Customer { get; set; }
    public List<SalesOrderDetailDto> Details { get; set; } = new();
}