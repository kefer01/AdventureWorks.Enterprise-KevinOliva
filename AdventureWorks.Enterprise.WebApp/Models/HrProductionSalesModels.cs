namespace AdventureWorks.Enterprise.WebApp.Models;

public class EmployeeDepartmentHistoryDto
{
    public int BusinessEntityId { get; set; }
    public short DepartmentId { get; set; }
    public byte ShiftId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    public string? DepartmentName { get; set; }
    public string? DepartmentGroupName { get; set; }
}

public class EmployeeDto
{
    public int BusinessEntityId { get; set; }
    public string? NationalIdNumber { get; set; }
    public string? LoginId { get; set; }
    public short? OrganizationLevel { get; set; }
    public string? JobTitle { get; set; }
    public DateTime BirthDate { get; set; }
    public string? MaritalStatus { get; set; }
    public string? Gender { get; set; }
    public DateTime HireDate { get; set; }
    public bool SalariedFlag { get; set; }
    public short VacationHours { get; set; }
    public short SickLeaveHours { get; set; }
    public bool CurrentFlag { get; set; }
    public List<EmployeeDepartmentHistoryDto> DepartmentHistory { get; set; } = new();
    public List<string> DepartmentNames { get; set; } = new();
    public string? PrimaryDepartmentName => DepartmentNames.FirstOrDefault();
}

public class EmployeeCreateModel
{
    public int BusinessEntityId { get; set; } // debe existir Person
    public string NationalIdNumber { get; set; } = string.Empty;
    public string LoginId { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; } = DateTime.UtcNow.AddYears(-25);
    public string MaritalStatus { get; set; } = "S";
    public string Gender { get; set; } = "M";
    public DateTime HireDate { get; set; } = DateTime.UtcNow.Date;
    public bool SalariedFlag { get; set; } = true;
    public short VacationHours { get; set; } = 0;
    public short SickLeaveHours { get; set; } = 0;
    public bool CurrentFlag { get; set; } = true;
}

public class EmployeeUpdateModel
{
    public string? NationalIdNumber { get; set; }
    public string? LoginId { get; set; }
    public string? JobTitle { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? MaritalStatus { get; set; }
    public string? Gender { get; set; }
    public DateTime? HireDate { get; set; }
    public bool? SalariedFlag { get; set; }
    public short? VacationHours { get; set; }
    public short? SickLeaveHours { get; set; }
    public bool? CurrentFlag { get; set; }
}

public class DepartmentDto
{
    public short DepartmentId { get; set; }
    public string? Name { get; set; }
    public string? GroupName { get; set; }
    public int? CurrentEmployeeCount { get; set; }
    public int? TotalEmployeeCount { get; set; }
}

public class DepartmentCreateModel
{
    public string Name { get; set; } = string.Empty;
    public string GroupName { get; set; } = string.Empty;
}

public class WorkOrderDto
{
    public int WorkOrderId { get; set; }
    public int ProductId { get; set; }
    public int OrderQty { get; set; }
    public int ScrappedQty { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime DueDate { get; set; }
    public int? ScrapReasonId { get; set; }
    public string? ProductName { get; set; }
}

public class WorkOrderCreateModel
{
    public int ProductId { get; set; }
    public int OrderQty { get; set; }
    public int ScrappedQty { get; set; }
    public DateTime StartDate { get; set; } = DateTime.UtcNow.Date;
    public DateTime DueDate { get; set; } = DateTime.UtcNow.Date.AddDays(7);
}

public class WorkOrderUpdateModel : WorkOrderCreateModel
{
    public DateTime? EndDate { get; set; }
    public int? ScrapReasonId { get; set; }
}

// Report models
public class LongestTenureEmployeeReport
{
    public int BusinessEntityID { get; set; }
    public string LoginID { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string DepartmentGroup { get; set; } = string.Empty;
    public DateTime DepartmentStartDate { get; set; }
    public int DaysInCurrentDepartment { get; set; }
    public decimal YearsInCurrentDepartment { get; set; }
}

public class TopSellingProductReport
{
    public int ProductID { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductNumber { get; set; } = string.Empty;
    public string? SubcategoryName { get; set; }
    public int TotalQuantitySold { get; set; }
    public int NumberOfOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal AverageUnitPrice { get; set; }
}

public class LowInventoryProductReport
{
    public int ProductID { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductNumber { get; set; } = string.Empty;
    public string? SubcategoryName { get; set; }
    public int TotalInventory { get; set; }
    public int LocationCount { get; set; }
    public int MinLocationQuantity { get; set; }
    public int MaxLocationQuantity { get; set; }
    public string InventoryStatus { get; set; } = string.Empty;
}

public class SalesPerformanceByTerritoryReport
{
    public int? TerritoryID { get; set; }
    public int OrderCount { get; set; }
    public int UniqueCustomers { get; set; }
    public decimal TotalSales { get; set; }
    public decimal AverageOrderValue { get; set; }
}
