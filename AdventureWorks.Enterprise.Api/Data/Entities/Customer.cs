using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data.Entities
{
    /// <summary>
    /// Represents a customer in the AdventureWorks system
    /// </summary>
    [Table("Customer", Schema = "Sales")]
    public class Customer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomerId { get; set; }

        public int? PersonId { get; set; }

        public int? StoreId { get; set; }

        public int? TerritoryId { get; set; }

        [StringLength(15)]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public string? AccountNumber { get; set; }

        [Required]
        public Guid RowGuid { get; set; }

        [Required]
        public DateTime ModifiedDate { get; set; }

        // Navigation properties
        [ForeignKey("PersonId")]
        public virtual Person? Person { get; set; }

        public virtual ICollection<SalesOrderHeader> SalesOrderHeaders { get; set; } = new List<SalesOrderHeader>();
    }
}