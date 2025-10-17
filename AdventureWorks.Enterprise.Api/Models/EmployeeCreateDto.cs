using System.ComponentModel.DataAnnotations;

namespace AdventureWorks.Enterprise.Api.Models
{
    /// <summary>
    /// DTO para la creación de empleados (requiere BusinessEntityId existente)
    /// </summary>
    public class EmployeeCreateDto
    {
        /// <summary>
        /// ID de la entidad de negocio (debe existir en Person.Person)
        /// </summary>
        [Required(ErrorMessage = "El Business Entity ID es requerido")]
        [Range(1, int.MaxValue, ErrorMessage = "El Business Entity ID debe ser mayor que 0")]
        public int BusinessEntityId { get; set; }

        /// <summary>
        /// Número de identificación nacional del empleado
        /// </summary>
        [Required(ErrorMessage = "El número de identificación nacional es requerido")]
        [StringLength(15, ErrorMessage = "El número de identificación no puede exceder 15 caracteres")]
        public string NationalIdNumber { get; set; } = string.Empty;

        /// <summary>
        /// ID de login del empleado
        /// </summary>
        [Required(ErrorMessage = "El ID de login es requerido")]
        [StringLength(256, ErrorMessage = "El ID de login no puede exceder 256 caracteres")]
        public string LoginId { get; set; } = string.Empty;

        /// <summary>
        /// Título del puesto de trabajo
        /// </summary>
        [Required(ErrorMessage = "El título del trabajo es requerido")]
        [StringLength(50, ErrorMessage = "El título del trabajo no puede exceder 50 caracteres")]
        public string JobTitle { get; set; } = string.Empty;

        /// <summary>
        /// Fecha de nacimiento
        /// </summary>
        [Required(ErrorMessage = "La fecha de nacimiento es requerida")]
        public DateTime BirthDate { get; set; }

        /// <summary>
        /// Estado civil (S = Single, M = Married)
        /// </summary>
        [Required(ErrorMessage = "El estado civil es requerido")]
        [StringLength(1, MinimumLength = 1, ErrorMessage = "El estado civil debe ser un caracter")]
        [RegularExpression("[SM]", ErrorMessage = "El estado civil debe ser 'S' (Single) o 'M' (Married)")]
        public string MaritalStatus { get; set; } = string.Empty;

        /// <summary>
        /// Género (M = Male, F = Female)
        /// </summary>
        [Required(ErrorMessage = "El género es requerido")]
        [StringLength(1, MinimumLength = 1, ErrorMessage = "El género debe ser un caracter")]
        [RegularExpression("[MF]", ErrorMessage = "El género debe ser 'M' (Male) o 'F' (Female)")]
        public string Gender { get; set; } = string.Empty;

        /// <summary>
        /// Fecha de contratación
        /// </summary>
        [Required(ErrorMessage = "La fecha de contratación es requerida")]
        public DateTime HireDate { get; set; }

        /// <summary>
        /// Indica si el empleado es asalariado
        /// </summary>
        public bool SalariedFlag { get; set; } = true;

        /// <summary>
        /// Horas de vacaciones acumuladas
        /// </summary>
        [Range(0, 9999, ErrorMessage = "Las horas de vacaciones deben estar entre 0 y 9999")]
        public short VacationHours { get; set; } = 0;

        /// <summary>
        /// Horas de permiso por enfermedad acumuladas
        /// </summary>
        [Range(0, 9999, ErrorMessage = "Las horas de permiso por enfermedad deben estar entre 0 y 9999")]
        public short SickLeaveHours { get; set; } = 0;

        /// <summary>
        /// Indica si el empleado está actualmente empleado
        /// </summary>
        public bool CurrentFlag { get; set; } = true;
    }

    /// <summary>
    /// DTO para crear Person y Employee juntos en una sola operación
    /// </summary>
    public class EmployeeWithPersonCreateDto
    {
        // Propiedades de Person
        /// <summary>
        /// Tipo de persona (EM = Employee)
        /// </summary>
        [Required(ErrorMessage = "El tipo de persona es requerido")]
        [StringLength(2, ErrorMessage = "El tipo de persona debe tener máximo 2 caracteres")]
        public string PersonType { get; set; } = "EM";

        /// <summary>
        /// Estilo del nombre
        /// </summary>
        public bool NameStyle { get; set; } = false;

        /// <summary>
        /// Título de la persona (Mr., Mrs., etc.)
        /// </summary>
        [StringLength(8, ErrorMessage = "El título no puede exceder 8 caracteres")]
        public string? Title { get; set; }

        /// <summary>
        /// Nombre
        /// </summary>
        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Segundo nombre
        /// </summary>
        [StringLength(50, ErrorMessage = "El segundo nombre no puede exceder 50 caracteres")]
        public string? MiddleName { get; set; }

        /// <summary>
        /// Apellido
        /// </summary>
        [Required(ErrorMessage = "El apellido es requerido")]
        [StringLength(50, ErrorMessage = "El apellido no puede exceder 50 caracteres")]
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Sufijo (Jr., Sr., etc.)
        /// </summary>
        [StringLength(10, ErrorMessage = "El sufijo no puede exceder 10 caracteres")]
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

        // Propiedades de Employee
        /// <summary>
        /// Número de identificación nacional del empleado
        /// </summary>
        [Required(ErrorMessage = "El número de identificación nacional es requerido")]
        [StringLength(15, ErrorMessage = "El número de identificación no puede exceder 15 caracteres")]
        public string NationalIdNumber { get; set; } = string.Empty;

        /// <summary>
        /// ID de login del empleado
        /// </summary>
        [Required(ErrorMessage = "El ID de login es requerido")]
        [StringLength(256, ErrorMessage = "El ID de login no puede exceder 256 caracteres")]
        public string LoginId { get; set; } = string.Empty;

        /// <summary>
        /// Título del puesto de trabajo
        /// </summary>
        [Required(ErrorMessage = "El título del trabajo es requerido")]
        [StringLength(50, ErrorMessage = "El título del trabajo no puede exceder 50 caracteres")]
        public string JobTitle { get; set; } = string.Empty;

        /// <summary>
        /// Fecha de nacimiento
        /// </summary>
        [Required(ErrorMessage = "La fecha de nacimiento es requerida")]
        public DateTime BirthDate { get; set; }

        /// <summary>
        /// Estado civil (S = Single, M = Married)
        /// </summary>
        [Required(ErrorMessage = "El estado civil es requerido")]
        [StringLength(1, MinimumLength = 1, ErrorMessage = "El estado civil debe ser un caracter")]
        [RegularExpression("[SM]", ErrorMessage = "El estado civil debe ser 'S' (Single) o 'M' (Married)")]
        public string MaritalStatus { get; set; } = string.Empty;

        /// <summary>
        /// Género (M = Male, F = Female)
        /// </summary>
        [Required(ErrorMessage = "El género es requerido")]
        [StringLength(1, MinimumLength = 1, ErrorMessage = "El género debe ser un caracter")]
        [RegularExpression("[MF]", ErrorMessage = "El género debe ser 'M' (Male) o 'F' (Female)")]
        public string Gender { get; set; } = string.Empty;

        /// <summary>
        /// Fecha de contratación
        /// </summary>
        [Required(ErrorMessage = "La fecha de contratación es requerida")]
        public DateTime HireDate { get; set; }

        /// <summary>
        /// Indica si el empleado es asalariado
        /// </summary>
        public bool SalariedFlag { get; set; } = true;

        /// <summary>
        /// Horas de vacaciones acumuladas
        /// </summary>
        [Range(0, 9999, ErrorMessage = "Las horas de vacaciones deben estar entre 0 y 9999")]
        public short VacationHours { get; set; } = 0;

        /// <summary>
        /// Horas de permiso por enfermedad acumuladas
        /// </summary>
        [Range(0, 9999, ErrorMessage = "Las horas de permiso por enfermedad deben estar entre 0 y 9999")]
        public short SickLeaveHours { get; set; } = 0;

        /// <summary>
        /// Indica si el empleado está actualmente empleado
        /// </summary>
        public bool CurrentFlag { get; set; } = true;
    }

    /// <summary>
    /// DTO para actualizaciones parciales de empleados
    /// </summary>
    public class EmployeeUpdateDto
    {
        /// <summary>
        /// Número de identificación nacional del empleado
        /// </summary>
        [StringLength(15, ErrorMessage = "El número de identificación no puede exceder 15 caracteres")]
        public string? NationalIdNumber { get; set; }

        /// <summary>
        /// ID de login del empleado
        /// </summary>
        [StringLength(256, ErrorMessage = "El ID de login no puede exceder 256 caracteres")]
        public string? LoginId { get; set; }

        /// <summary>
        /// Título del puesto de trabajo
        /// </summary>
        [StringLength(50, ErrorMessage = "El título del trabajo no puede exceder 50 caracteres")]
        public string? JobTitle { get; set; }

        /// <summary>
        /// Fecha de nacimiento
        /// </summary>
        public DateTime? BirthDate { get; set; }

        /// <summary>
        /// Estado civil (S = Single, M = Married)
        /// </summary>
        [StringLength(1, MinimumLength = 1, ErrorMessage = "El estado civil debe ser un caracter")]
        [RegularExpression("[SM]", ErrorMessage = "El estado civil debe ser 'S' (Single) o 'M' (Married)")]
        public string? MaritalStatus { get; set; }

        /// <summary>
        /// Género (M = Male, F = Female)
        /// </summary>
        [StringLength(1, MinimumLength = 1, ErrorMessage = "El género debe ser un caracter")]
        [RegularExpression("[MF]", ErrorMessage = "El género debe ser 'M' (Male) o 'F' (Female)")]
        public string? Gender { get; set; }

        /// <summary>
        /// Fecha de contratación
        /// </summary>
        public DateTime? HireDate { get; set; }

        /// <summary>
        /// Indica si el empleado es asalariado
        /// </summary>
        public bool? SalariedFlag { get; set; }

        /// <summary>
        /// Horas de vacaciones acumuladas
        /// </summary>
        [Range(0, 9999, ErrorMessage = "Las horas de vacaciones deben estar entre 0 y 9999")]
        public short? VacationHours { get; set; }

        /// <summary>
        /// Horas de permiso por enfermedad acumuladas
        /// </summary>
        [Range(0, 9999, ErrorMessage = "Las horas de permiso por enfermedad deben estar entre 0 y 9999")]
        public short? SickLeaveHours { get; set; }

        /// <summary>
        /// Indica si el empleado está actualmente empleado
        /// </summary>
        public bool? CurrentFlag { get; set; }
    }
}