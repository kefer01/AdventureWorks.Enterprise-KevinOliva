namespace AdventureWorks.Enterprise.Api.Models
{
    public class PersonDto
    {
        public int BusinessEntityId { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? FullName => string.Join(" ", new[] { FirstName, MiddleName, LastName }.Where(n => !string.IsNullOrWhiteSpace(n)));
    }

    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public int? PersonId { get; set; }
        public int? StoreId { get; set; }
        public int? TerritoryId { get; set; }
        public string? AccountNumber { get; set; }
        public Guid RowGuid { get; set; }
        public DateTime ModifiedDate { get; set; }
        public PersonDto? Person { get; set; }
        public short DepartmentId { get; set; } // Debe ser short, no int
    }
}