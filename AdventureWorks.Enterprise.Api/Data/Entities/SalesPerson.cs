using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data.Entities
{
    /// <summary>
    /// Represents a sales person in the AdventureWorks system
    /// </summary>
    [Table("SalesPerson", Schema = "Sales")]
    public class SalesPerson
    {
        [Key]
        public int BusinessEntityId { get; set; }

        public int? TerritoryId { get; set; }

        [Column(TypeName = "money")]
        public decimal? SalesQuota { get; set; }

        [Required]
        [Column(TypeName = "money")]
        public decimal Bonus { get; set; }

        [Required]
        [Column(TypeName = "smallmoney")]
        public decimal CommissionPct { get; set; }

        [Required]
        [Column(TypeName = "money")]
        public decimal SalesYtd { get; set; }

        [Required]
        [Column(TypeName = "money")]
        public decimal SalesLastYear { get; set; }

        [Required]
        public Guid RowGuid { get; set; }

        [Required]
        public DateTime ModifiedDate { get; set; }

        // Navigation properties
        public virtual ICollection<SalesOrderHeader> SalesOrderHeaders { get; set; } = new List<SalesOrderHeader>();
    }
}