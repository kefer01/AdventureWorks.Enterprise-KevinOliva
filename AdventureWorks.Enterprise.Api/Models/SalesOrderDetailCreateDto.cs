using System.ComponentModel.DataAnnotations;

namespace AdventureWorks.Enterprise.Api.Models
{
    /// <summary>
    /// DTO for creating SalesOrderDetail
    /// </summary>
    public class SalesOrderDetailCreateDto
    {
        [StringLength(25)]
        public string? CarrierTrackingNumber { get; set; }

        [Required]
        [Range(1, short.MaxValue, ErrorMessage = "OrderQty must be greater than 0")]
        public short OrderQty { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "ProductId must be greater than 0")]
        public int ProductId { get; set; }

        [Required]
        public int SpecialOfferId { get; set; } = 1; // Default special offer

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "UnitPrice must be greater than 0")]
        public decimal UnitPrice { get; set; }

        [Range(0, 1, ErrorMessage = "UnitPriceDiscount must be between 0 and 1")]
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
}