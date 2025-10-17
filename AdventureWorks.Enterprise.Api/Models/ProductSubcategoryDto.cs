namespace AdventureWorks.Enterprise.Api.Models
{
    public class ProductSubcategoryDto
    {
        public int ProductSubcategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ProductCategoryId { get; set; }
        public Guid RowGuid { get; set; }
        public DateTime ModifiedDate { get; set; }
    }
}