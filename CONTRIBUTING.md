# Guía de Contribución - AdventureWorks Enterprise

¡Gracias por tu interés en contribuir a AdventureWorks Enterprise! ??

## ?? Tabla de Contenidos

- [Código de Conducta](#código-de-conducta)
- [¿Cómo puedo contribuir?](#cómo-puedo-contribuir)
- [Guías de Desarrollo](#guías-de-desarrollo)
- [Proceso de Pull Request](#proceso-de-pull-request)
- [Convenciones de Código](#convenciones-de-código)
- [Configuración del Entorno](#configuración-del-entorno)

## ?? Código de Conducta

Este proyecto y todos los participantes están gobernados por nuestro [Código de Conducta](CODE_OF_CONDUCT.md). Al participar, se espera que mantengas este código.

## ?? ¿Cómo puedo contribuir?

### ?? Reportando Bugs

- Usa el [template de bug report](.github/ISSUE_TEMPLATE/bug_report.md)
- Incluye pasos detallados para reproducir
- Proporciona información del entorno
- Agrega logs y screenshots si es relevante

### ? Sugiriendo Mejoras

- Usa el [template de feature request](.github/ISSUE_TEMPLATE/feature_request.md)
- Explica el problema que resuelve
- Describe la solución propuesta
- Considera alternativas

### ?? Contribuciones de Código

1. **Fork** el repositorio
2. **Crea** una rama feature (`git checkout -b feature/AmazingFeature`)
3. **Commit** tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. **Push** a la rama (`git push origin feature/AmazingFeature`)
5. **Abre** un Pull Request

## ??? Guías de Desarrollo

### Estructura de Ramas

- `main` - Código de producción estable
- `develop` - Rama de desarrollo principal
- `feature/*` - Nuevas características
- `bugfix/*` - Corrección de bugs
- `hotfix/*` - Correcciones críticas para producción

### Commits

Usa [Conventional Commits](https://www.conventionalcommits.org/):

```
type(scope): description

[optional body]

[optional footer(s)]
```

**Tipos:**
- `feat`: Nueva característica
- `fix`: Corrección de bug
- `docs`: Cambios en documentación
- `style`: Formateo, espacios, etc.
- `refactor`: Refactoring de código
- `test`: Agregando tests
- `chore`: Mantenimiento

**Ejemplos:**
```
feat(api): add employee search endpoint
fix(webapp): resolve pagination issue in products table
docs(readme): update installation instructions
test(controllers): add unit tests for customers controller
```

## ?? Proceso de Pull Request

### Antes de Enviar

1. **Asegúrate que compila**:
   ```bash
   dotnet build
   ```

2. **Ejecuta todas las pruebas**:
   ```bash
   dotnet test
   ```

3. **Verifica el formato del código**:
   ```bash
   dotnet format
   ```

4. **Actualiza documentación** si es necesario

### Durante la Revisión

- Responde a comentarios de manera constructiva
- Realiza cambios solicitados en commits separados
- Mantén la conversación enfocada en el código

### Después de la Aprobación

- Squash commits si es solicitado
- El merge será realizado por un maintainer

## ?? Convenciones de Código

### C# (.NET 8)

```csharp
// ? Correcto
public class ProductService
{
    private readonly IRepository<Product> _repository;
    
    public ProductService(IRepository<Product> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }
    
    public async Task<Product?> GetByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("ID must be positive", nameof(id));
            
        return await _repository.GetByIdAsync(id);
    }
}
```

### Blazor Components

```razor
@* ? Correcto *@
<div class="product-card">
    <h3>@Product.Name</h3>
    <p class="price">@Product.Price.ToString("C")</p>
    
    @if (Product.IsAvailable)
    {
        <button class="btn btn-primary" @onclick="OnAddToCart">
            Add to Cart
        </button>
    }
</div>

@code {
    [Parameter] public Product Product { get; set; } = default!;
    [Parameter] public EventCallback<Product> OnProductSelected { get; set; }
    
    private async Task OnAddToCart()
    {
        await OnProductSelected.InvokeAsync(Product);
    }
}
```

### Naming Conventions

| Elemento | Convención | Ejemplo |
|----------|------------|---------|
| **Classes** | PascalCase | `ProductService` |
| **Methods** | PascalCase | `GetProductById()` |
| **Properties** | PascalCase | `ProductName` |
| **Fields** | _camelCase | `_repository` |
| **Parameters** | camelCase | `productId` |
| **Local Variables** | camelCase | `product` |
| **Constants** | PascalCase | `MaxRetryCount` |

### API Endpoints

```csharp
[HttpGet]
[Route("api/products")]
public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts(
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10)
{
    // Implementation
}

[HttpGet("api/products/{id:int}")]
public async Task<ActionResult<ProductDto>> GetProduct(int id)
{
    // Implementation
}
```

## ?? Configuración del Entorno

### Prerrequisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server LocalDB](https://docs.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) o [VS Code](https://code.visualstudio.com/)

### Setup Inicial

1. **Clonar el repositorio**:
   ```bash
   git clone https://github.com/your-username/AdventureWorks.Enterprise.git
   cd AdventureWorks.Enterprise
   ```

2. **Restaurar dependencias**:
   ```bash
   dotnet restore
   ```

3. **Configurar base de datos**:
   ```bash
   # Ejecutar scripts SQL en orden:
   # 1. ContextoBD.sql
   # 2. ScriptsAdventureWorks.Enterprise.sql
   ```

4. **Configurar appsettings.Development.json**:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=AdventureWorks2014;Trusted_Connection=true;"
     }
   }
   ```

5. **Ejecutar pruebas**:
   ```bash
   dotnet test
   ```

### Herramientas Recomendadas

#### Visual Studio Extensions
- ReSharper o CodeMaid
- SonarLint
- GitLens
- Blazor Syntax Highlighting

#### VS Code Extensions
- C# Dev Kit
- Blazor
- GitLens
- REST Client

### Debugging

#### API (AdventureWorks.Enterprise.Api)
```bash
cd AdventureWorks.Enterprise.Api
dotnet run --launch-profile "https"
# API disponible en: https://localhost:5001
```

#### WebApp (AdventureWorks.Enterprise.WebApp)
```bash
cd AdventureWorks.Enterprise.WebApp
dotnet run --launch-profile "https"
# WebApp disponible en: https://localhost:7001
```

## ?? Testing

### Ejecutar Pruebas

```bash
# Todas las pruebas
dotnet test

# Pruebas específicas
dotnet test --filter "Category=Unit"
dotnet test --filter "FullyQualifiedName~ProductsController"

# Con cobertura
dotnet test --collect:"XPlat Code Coverage"
```

### Escribir Pruebas

```csharp
[Fact]
public async Task GetProduct_WithValidId_ReturnsProduct()
{
    // Arrange
    var productId = 1;
    var expectedProduct = new Product { Id = productId, Name = "Test Product" };
    _mockRepository.Setup(x => x.GetByIdAsync(productId))
                  .ReturnsAsync(expectedProduct);

    // Act
    var result = await _controller.GetProduct(productId);

    // Assert
    result.Should().BeOfType<OkObjectResult>();
    var okResult = result as OkObjectResult;
    okResult?.Value.Should().BeEquivalentTo(expectedProduct);
}
```

## ?? Recursos Adicionales

- [Documentación de .NET 8](https://docs.microsoft.com/dotnet/)
- [Blazor Documentation](https://docs.microsoft.com/aspnet/core/blazor/)
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
- [xUnit Testing](https://xunit.net/)

## ? ¿Preguntas?

Si tienes preguntas, puedes:

1. Abrir un [issue](https://github.com/your-username/AdventureWorks.Enterprise/issues)
2. Enviar un email a: dev@adventureworks.com
3. Unirte a nuestro [Discord](https://discord.gg/adventureworks)

¡Gracias por contribuir! ??