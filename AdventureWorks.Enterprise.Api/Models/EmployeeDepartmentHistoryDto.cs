namespace AdventureWorks.Enterprise.Api.Models
{
    public class EmployeeDepartmentHistoryDto
    {
        public int BusinessEntityId { get; set; }
        public DateTime StartDate { get; set; }
        public short DepartmentId { get; set; }
        public byte ShiftId { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string? DepartmentName { get; set; }
        public string? DepartmentGroupName { get; set; }
    }
}