namespace AdventureWorks.Enterprise.Api.Models
{
    public class SalesOrderDetailDto
    {
        public int SalesOrderDetailId { get; set; }
        public short OrderQty { get; set; }
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public int SpecialOfferId { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal UnitPriceDiscount { get; set; }
        public decimal? LineTotal { get; set; }
    }
}
