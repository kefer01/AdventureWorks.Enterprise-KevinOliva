namespace AdventureWorks.Enterprise.Api.Models
{
    public class ProductInventoryDto
    {
        public int ProductId { get; set; }
        public short LocationId { get; set; }
        public string Shelf { get; set; } = string.Empty;
        public byte Bin { get; set; }
        public short Quantity { get; set; }
        public Guid RowGuid { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string? ProductName { get; set; }
        public string? ProductNumber { get; set; }
    }
}