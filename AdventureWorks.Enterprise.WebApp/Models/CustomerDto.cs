namespace AdventureWorks.Enterprise.WebApp.Models;

public class CustomerDto
{
    public int CustomerId { get; set; }
    public string? AccountNumber { get; set; }
    public int? TerritoryId { get; set; }

    // Nuevos campos opcionales (se reciben del API si existen)
    public int? PersonId { get; set; }
    public int? StoreId { get; set; }
    public Guid RowGuid { get; set; }
    public DateTime ModifiedDate { get; set; }
    public short DepartmentId { get; set; }

    public PersonDto? Person { get; set; }
}

public class PersonDto
{
    public int BusinessEntityId { get; set; }
   public string? FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string? LastName { get; set; }
    public string? FullName { get; set; }
}

public class CustomerCreateModel
{
    public int? PersonId { get; set; }
    public int? StoreId { get; set; }
    public int? TerritoryId { get; set; }
}

public class CustomerUpdateModel
{
    public int? PersonId { get; set; }
    public int? StoreId { get; set; }
    public int? TerritoryId { get; set; }
}