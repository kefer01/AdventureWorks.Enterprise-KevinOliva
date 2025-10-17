using System.ComponentModel.DataAnnotations;

namespace AdventureWorks.Enterprise.Api.Models
{
    /// <summary>
    /// DTO para la creación de un nuevo cliente
    /// </summary>
    public class CustomerCreateDto
    {
        /// <summary>
        /// ID de la persona asociada al cliente (opcional)
        /// </summary>
        public int? PersonId { get; set; }

        /// <summary>
        /// ID de la tienda asociada al cliente (opcional)
        /// </summary>
        public int? StoreId { get; set; }

        /// <summary>
        /// ID del territorio asociado al cliente (opcional)
        /// </summary>
        public int? TerritoryId { get; set; }

        // AccountNumber se eliminó porque es una columna calculada en la base de datos
        // y se genera automáticamente por SQL Server
    }
}