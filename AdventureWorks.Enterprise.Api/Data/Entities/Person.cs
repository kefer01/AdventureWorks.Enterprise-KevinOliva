using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data.Entities
{
    [Table("Person", Schema = "Person")]
    public class Person
    {
        [Key]
        public int BusinessEntityId { get; set; } // Sin DatabaseGenerated - será asignado manualmente

        [Required]
        [StringLength(2)]
        public string PersonType { get; set; } = string.Empty;

        [Required]
        public bool NameStyle { get; set; } = false;

        [StringLength(8)]
        public string? Title { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? MiddleName { get; set; }

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [StringLength(10)]
        public string? Suffix { get; set; }

        [Required]
        public int EmailPromotion { get; set; } = 0;

        public string? AdditionalContactInfo { get; set; }
        public string? Demographics { get; set; }

        [Required]
        public Guid RowGuid { get; set; }

        [Required]
        public DateTime ModifiedDate { get; set; }

        // Navigation property
        public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
    }
}