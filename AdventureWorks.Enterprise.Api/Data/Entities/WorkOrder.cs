using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data.Entities
{
    /// <summary>
    /// Represents a work order in the AdventureWorks system
    /// </summary>
    [Table("WorkOrder", Schema = "Production")]
    public class WorkOrder
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int WorkOrderId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        public int OrderQty { get; set; }

        public int? StockedQty { get; set; }

        [Required]
        public short ScrappedQty { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        public short? ScrapReasonId { get; set; }

        [Required]
        public DateTime ModifiedDate { get; set; }

        // Navigation properties
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; } = null!;
    }
}