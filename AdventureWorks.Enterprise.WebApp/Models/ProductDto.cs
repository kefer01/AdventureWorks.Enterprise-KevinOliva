using System.ComponentModel.DataAnnotations;

namespace AdventureWorks.Enterprise.WebApp.Models;

public class ProductDto
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ProductNumber { get; set; }
    public string? Color { get; set; }
    public decimal ListPrice { get; set; }
    public string? ProductSubcategoryName { get; set; }
    public short SafetyStockLevel { get; set; }
}

public class ProductCreateModel
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    public string Name { get; set; } = "";
    [Required(ErrorMessage = "El número es obligatorio")]
    public string ProductNumber { get; set; } = "";
    public string? Color { get; set; }
    [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
    public decimal ListPrice { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "El stock minimo del producto debe ser mayor a 0")]
    public short SafetyStockLevel { get; set; }
}

public class ProductUpdateModel
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    public string Name { get; set; } = "";
    [Required(ErrorMessage = "El número es obligatorio")]
    public string ProductNumber { get; set; } = "";
    public string? Color { get; set; }
    [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
    public decimal ListPrice { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "El stock minimo del producto debe ser mayor a 0")]
    public short SafetyStockLevel { get; set; }
}
