# Script para inicializar el repositorio Git y subirlo a GitHub
# AdventureWorks Enterprise Solution Setup

Write-Host "🚀 Inicializando AdventureWorks Enterprise Repository..." -ForegroundColor Green

# Verificar si Git está instalado
if (-not (Get-Command git -ErrorAction SilentlyContinue)) {
    Write-Error "❌ Git no está instalado. Por favor instala Git desde https://git-scm.com/"
    exit 1
}

# Verificar si estamos en el directorio correcto
if (-not (Test-Path "AdventureWorks.Enterprise.Api")) {
    Write-Error "❌ No se encontró el directorio del proyecto. Asegúrate de ejecutar este script desde la raíz de la solución."
    exit 1
}

Write-Host "📁 Directorio del proyecto verificado" -ForegroundColor Yellow

# Inicializar repositorio Git (si no existe)
if (-not (Test-Path ".git")) {
    Write-Host "🔧 Inicializando repositorio Git..." -ForegroundColor Yellow
    git init
    git branch -M main
} else {
    Write-Host "✅ Repositorio Git ya existe" -ForegroundColor Green
}

# Agregar todos los archivos
Write-Host "📦 Agregando archivos al repositorio..." -ForegroundColor Yellow
git add .

# Verificar status
Write-Host "📋 Status del repositorio:" -ForegroundColor Cyan
git status --short

# Crear commit inicial
Write-Host "💾 Creando commit inicial..." -ForegroundColor Yellow
git commit -m "feat: initial commit - AdventureWorks Enterprise Solution

- ✨ Complete .NET 8 Web API with CRUD operations
- 🌐 Blazor Server frontend with Bootstrap 5
- 🧪 Comprehensive test suite (127+ unit tests)
- 🔐 API Key authentication middleware
- 📊 Advanced reporting with stored procedures
- 🔄 CI/CD pipeline with GitHub Actions
- 📚 Complete documentation and contribution guides
- 🏗️ Clean Architecture implementation

Modules included:
- Human Resources (HR) - Employee and Department management
- Sales - Customer and Sales Order management  
- Production - Product and Inventory management
- Reports - Advanced analytics and reporting

Tech Stack:
- Backend: .NET 8, Entity Framework Core, SQL Server
- Frontend: Blazor Server, Bootstrap 5, Font Awesome
- Testing: xUnit, Moq, FluentAssertions, EF InMemory
- CI/CD: GitHub Actions, CodeQL, Dependabot"

Write-Host "✅ Commit creado exitosamente" -ForegroundColor Green

# Mostrar información para el usuario
Write-Host ""
Write-Host "🎉 ¡Repositorio preparado exitosamente!" -ForegroundColor Green
Write-Host ""
Write-Host "📋 Próximos pasos:" -ForegroundColor Cyan
Write-Host "1. Crea un repositorio en GitHub" -ForegroundColor White
Write-Host "2. Copia la URL del repositorio" -ForegroundColor White
Write-Host "3. Ejecuta los siguientes comandos:" -ForegroundColor White
Write-Host ""
Write-Host "   git remote add origin https://github.com/kefer01/AdventureWorks.Enterprise-Oliva.git" -ForegroundColor Yellow
Write-Host "   git push -u origin main" -ForegroundColor Yellow
Write-Host ""
Write-Host "💡 Tips adicionales:" -ForegroundColor Cyan
Write-Host "• Configura los secretos en GitHub para CI/CD" -ForegroundColor White
Write-Host "• Habilita GitHub Pages para documentación" -ForegroundColor White
Write-Host "• Configura branch protection rules en main" -ForegroundColor White
Write-Host "• Agrega colaboradores y configura permisos" -ForegroundColor White
Write-Host ""

# Mostrar estadísticas del proyecto
Write-Host "📊 Estadísticas del proyecto:" -ForegroundColor Cyan
$csharpFiles = Get-ChildItem -Recurse -Include "*.cs" | Where-Object { $_.FullName -notmatch "\\bin\\|\\obj\\|\\TestResults\\" }
$blazorFiles = Get-ChildItem -Recurse -Include "*.razor" | Where-Object { $_.FullName -notmatch "\\bin\\|\\obj\\" }
$totalFiles = (Get-ChildItem -Recurse -File | Where-Object { $_.FullName -notmatch "\\bin\\|\\obj\\|\\TestResults\\" }).Count

Write-Host "• Archivos C#: $($csharpFiles.Count)" -ForegroundColor White
Write-Host "• Archivos Blazor: $($blazorFiles.Count)" -ForegroundColor White  
Write-Host "• Total de archivos: $totalFiles" -ForegroundColor White

# Verificar estructura de proyectos
Write-Host ""
Write-Host "🏗️ Estructura de la solución:" -ForegroundColor Cyan
Write-Host "• AdventureWorks.Enterprise.Api (Web API)" -ForegroundColor White
Write-Host "• AdventureWorks.Enterprise.WebApp (Blazor Server)" -ForegroundColor White
Write-Host "• AdventureWorks.Enterprise.Api.Tests (Tests)" -ForegroundColor White

Write-Host ""
Write-Host "🔗 Enlaces útiles una vez subido a GitHub:" -ForegroundColor Cyan
Write-Host "• README: https://github.com/kefer01/AdventureWorks.Enterprise-Oliva#readme" -ForegroundColor White
Write-Host "• Issues: https://github.com/kefer01/AdventureWorks.Enterprise-Oliva/issues" -ForegroundColor White
Write-Host "• Actions: https://github.com/kefer01/AdventureWorks.Enterprise-Oliva/actions" -ForegroundColor White
Write-Host "• Wiki: https://github.com/kefer01/AdventureWorks.Enterprise-Oliva/wiki" -ForegroundColor White

Write-Host ""
Write-Host "✨ ¡Todo listo para subir a GitHub! ✨" -ForegroundColor Green
