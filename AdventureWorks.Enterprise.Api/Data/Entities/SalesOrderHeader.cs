using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data.Entities
{
    /// <summary>
    /// Represents a sales order header in the AdventureWorks system
    /// </summary>
    [Table("SalesOrderHeader", Schema = "Sales")]
    public class SalesOrderHeader
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SalesOrderId { get; set; }

        [Required]
        public byte RevisionNumber { get; set; }

        [Required]
        public DateTime OrderDate { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        public DateTime? ShipDate { get; set; }

        [Required]
        public byte Status { get; set; }

        [Required]
        public bool OnlineOrderFlag { get; set; }

        [StringLength(25)]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public string? SalesOrderNumber { get; set; }

        [StringLength(25)]
        public string? PurchaseOrderNumber { get; set; }

        [StringLength(15)]
        public string? AccountNumber { get; set; }

        [Required]
        public int CustomerId { get; set; }

        public int? SalesPersonId { get; set; }

        public int? TerritoryId { get; set; }

        [Required]
        public int BillToAddressId { get; set; }

        [Required]
        public int ShipToAddressId { get; set; }

        [Required]
        public int ShipMethodId { get; set; }

        public int? CreditCardId { get; set; }

        [StringLength(15)]
        public string? CreditCardApprovalCode { get; set; }

        public int? CurrencyRateId { get; set; }

        [Required]
        [Column(TypeName = "money")]
        public decimal SubTotal { get; set; }

        [Required]
        [Column(TypeName = "money")]
        public decimal TaxAmt { get; set; }

        [Required]
        [Column(TypeName = "money")]
        public decimal Freight { get; set; }

        [Column(TypeName = "money")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal? TotalDue { get; set; }

        [StringLength(128)]
        public string? Comment { get; set; }

        [Required]
        public Guid RowGuid { get; set; }

        [Required]
        public DateTime ModifiedDate { get; set; }

        // Navigation properties
        [ForeignKey("CustomerId")]
        public virtual Customer Customer { get; set; } = null!;

        [ForeignKey("SalesPersonId")]
        public virtual SalesPerson? SalesPerson { get; set; }

        public virtual ICollection<SalesOrderDetail> SalesOrderDetails { get; set; } = new List<SalesOrderDetail>();
    }
}