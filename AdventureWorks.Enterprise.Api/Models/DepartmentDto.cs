using System.ComponentModel.DataAnnotations;

namespace AdventureWorks.Enterprise.Api.Models
{
    /// <summary>
    /// DTO para mostrar información de un departamento
    /// </summary>
    public class DepartmentDto
    {
        public short DepartmentId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string GroupName { get; set; } = string.Empty;
        
        public DateTime ModifiedDate { get; set; }
        
        // Información adicional para las consultas
        public int? CurrentEmployeeCount { get; set; }
        public int? TotalEmployeeCount { get; set; }
    }

    /// <summary>
    /// DTO para la creación y actualización de departamentos
    /// </summary>
    public class DepartmentCreateDto
    {
        /// <summary>
        /// Nombre del departamento
        /// </summary>
        [Required(ErrorMessage = "El nombre del departamento es requerido")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Nombre del grupo al que pertenece el departamento
        /// </summary>
        [Required(ErrorMessage = "El nombre del grupo es requerido")]
        [StringLength(50, ErrorMessage = "El nombre del grupo no puede exceder 50 caracteres")]
        public string GroupName { get; set; } = string.Empty;
    }
}