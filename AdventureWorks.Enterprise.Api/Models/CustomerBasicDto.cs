namespace AdventureWorks.Enterprise.Api.Models
{
    /// <summary>
    /// Basic customer information for dropdowns and searches
    /// </summary>
    public class CustomerBasicDto
    {
        public int CustomerId { get; set; }
        public string? AccountNumber { get; set; }
        public int? TerritoryId { get; set; }
        public string? PersonFullName { get; set; }
    }
}
