using System.ComponentModel.DataAnnotations;

namespace AdventureWorks.Enterprise.Api.Models
{
    /// <summary>
    /// DTO para crear una nueva persona
    /// </summary>
    public class PersonCreateDto
    {
        /// <summary>
        /// Tipo de persona (IN = Individual, EM = Employee, SC = Store Contact, etc.)
        /// </summary>
        [StringLength(2, ErrorMessage = "PersonType debe tener máximo 2 caracteres")]
        public string? PersonType { get; set; } = "IN";

        /// <summary>
        /// Estilo del nombre
        /// </summary>
        public bool NameStyle { get; set; } = false;

        /// <summary>
        /// Título (Mr., Mrs., Dr., etc.)
        /// </summary>
        [StringLength(8, ErrorMessage = "Title no puede exceder 8 caracteres")]
        public string? Title { get; set; }

        /// <summary>
        /// Nombre (requerido)
        /// </summary>
        [Required(ErrorMessage = "FirstName es requerido")]
        [StringLength(50, ErrorMessage = "FirstName no puede exceder 50 caracteres")]
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Segundo nombre
        /// </summary>
        [StringLength(50, ErrorMessage = "MiddleName no puede exceder 50 caracteres")]
        public string? MiddleName { get; set; }

        /// <summary>
        /// Apellido (requerido)
        /// </summary>
        [Required(ErrorMessage = "LastName es requerido")]
        [StringLength(50, ErrorMessage = "LastName no puede exceder 50 caracteres")]
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Sufijo (Jr., Sr., etc.)
        /// </summary>
        [StringLength(10, ErrorMessage = "Suffix no puede exceder 10 caracteres")]
        public string? Suffix { get; set; }

        /// <summary>
        /// Promoción de email (0 = None, 1 = AdventureWorks, 2 = Partners, 3 = Both)
        /// </summary>
        [Range(0, 3, ErrorMessage = "EmailPromotion debe estar entre 0 y 3")]
        public int EmailPromotion { get; set; } = 0;

        /// <summary>
        /// Información de contacto adicional
        /// </summary>
        public string? AdditionalContactInfo { get; set; }

        /// <summary>
        /// Datos demográficos
        /// </summary>
        public string? Demographics { get; set; }
    }

    /// <summary>
    /// DTO para actualizar una persona existente
    /// </summary>
    public class PersonUpdateDto
    {
        /// <summary>
        /// Tipo de persona
        /// </summary>
        [StringLength(2, ErrorMessage = "PersonType debe tener máximo 2 caracteres")]
        public string? PersonType { get; set; }

        /// <summary>
        /// Estilo del nombre
        /// </summary>
        public bool? NameStyle { get; set; }

        /// <summary>
        /// Título
        /// </summary>
        [StringLength(8, ErrorMessage = "Title no puede exceder 8 caracteres")]
        public string? Title { get; set; }

        /// <summary>
        /// Nombre
        /// </summary>
        [StringLength(50, ErrorMessage = "FirstName no puede exceder 50 caracteres")]
        public string? FirstName { get; set; }

        /// <summary>
        /// Segundo nombre
        /// </summary>
        [StringLength(50, ErrorMessage = "MiddleName no puede exceder 50 caracteres")]
        public string? MiddleName { get; set; }

        /// <summary>
        /// Apellido
        /// </summary>
        [StringLength(50, ErrorMessage = "LastName no puede exceder 50 caracteres")]
        public string? LastName { get; set; }

        /// <summary>
        /// Sufijo
        /// </summary>
        [StringLength(10, ErrorMessage = "Suffix no puede exceder 10 caracteres")]
        public string? Suffix { get; set; }

        /// <summary>
        /// Promoción de email
        /// </summary>
        [Range(0, 3, ErrorMessage = "EmailPromotion debe estar entre 0 y 3")]
        public int? EmailPromotion { get; set; }

        /// <summary>
        /// Información de contacto adicional
        /// </summary>
        public string? AdditionalContactInfo { get; set; }

        /// <summary>
        /// Datos demográficos
        /// </summary>
        public string? Demographics { get; set; }
    }
}