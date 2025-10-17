using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data.Entities
{
    /// <summary>
    /// Represents the history of employees in departments
    /// </summary>
    [Table("EmployeeDepartmentHistory", Schema = "HumanResources")]
    public class EmployeeDepartmentHistory
    {
        [Key, Column(Order = 0)]
        public int BusinessEntityId { get; set; }

        [Key, Column(Order = 1)]
        public DateTime StartDate { get; set; }

        [Key, Column(Order = 2)]
        public short DepartmentId { get; set; }

        [Key, Column(Order = 3)]
        public byte ShiftId { get; set; }

        public DateTime? EndDate { get; set; }

        [Required]
        public DateTime ModifiedDate { get; set; }

        // Navigation properties
        [ForeignKey("BusinessEntityId")]
        public virtual Employee Employee { get; set; } = null!;

        [ForeignKey("DepartmentId")]
        public virtual Department Department { get; set; } = null!;
    }
}