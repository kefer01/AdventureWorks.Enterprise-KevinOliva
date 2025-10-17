using Microsoft.SqlServer.Types;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data.Entities
{
    /// <summary>
    /// Represents an employee in the AdventureWorks system
    /// </summary>
    [Table("Employee", Schema = "HumanResources")]
    public class Employee
    {
        [Key]
        public int BusinessEntityId { get; set; }

        [Required]
        [StringLength(15)]
        public string NationalIdNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(256)]
        public string LoginId { get; set; } = string.Empty;

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public short? OrganizationLevel { get; set; }

        [Required]
        [StringLength(50)]
        public string JobTitle { get; set; } = string.Empty;

        [Required]
        public DateTime BirthDate { get; set; }

        [Required]
        public string MaritalStatus { get; set; } = string.Empty;

        [Required]
        public string Gender { get; set; } = string.Empty;

        [Required]
        public DateTime HireDate { get; set; }

        [Required]
        public bool SalariedFlag { get; set; }

        [Required]
        public short VacationHours { get; set; }

        [Required]
        public short SickLeaveHours { get; set; }

        [Required]
        public bool CurrentFlag { get; set; }

        [Required]
        public Guid RowGuid { get; set; }

        [Required]
        public DateTime ModifiedDate { get; set; }

        // Navigation properties
        public virtual ICollection<EmployeeDepartmentHistory> EmployeeDepartmentHistories { get; set; } = new List<EmployeeDepartmentHistory>();
    }
}