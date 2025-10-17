using Microsoft.SqlServer.Types;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace AdventureWorks.Enterprise.Api.Models
{
    public class EmployeeDto
    {
        [Required]
        public int BusinessEntityId { get; set; }

        [Required, StringLength(15)]
        public string? NationalIdNumber { get; set; }

        [Required, StringLength(256)]
        public string? LoginId { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public short? OrganizationLevel { get; set; }

        [Required, StringLength(50)]
        public string? JobTitle { get; set; }

        [Required]
        public DateTime BirthDate { get; set; }

        [Required]
        public string? MaritalStatus { get; set; }

        [Required]
        public string? Gender { get; set; }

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

        public List<EmployeeDepartmentHistoryDto> DepartmentHistory { get; set; } = new();
        public List<string> DepartmentNames { get; set; } = new();
        public string? PrimaryDepartmentName => DepartmentNames.FirstOrDefault();
    }
}