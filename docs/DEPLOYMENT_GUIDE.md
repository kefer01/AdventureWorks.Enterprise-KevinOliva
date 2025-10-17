# ?? Guía de Despliegue - AdventureWorks Enterprise

## ?? Introducción

Esta guía proporciona instrucciones detalladas para el despliegue de **AdventureWorks Enterprise** en diferentes entornos, desde desarrollo local hasta producción empresarial.

## ??? Arquitectura de Despliegue

### Componentes del Sistema
```
???????????????????????????????????????????
?              Load Balancer              ?
???????????????????????????????????????????
?                Web Apps                 ?
?  ???????????????   ???????????????????  ?
?  ? Blazor App  ?   ?    Web API      ?  ?
?  ?   :7001     ?   ?     :5001       ?  ?
?  ???????????????   ???????????????????  ?
???????????????????????????????????????????
?              SQL Server                 ?
?            AdventureWorks2014           ?
???????????????????????????????????????????
```

## ?? Prerrequisitos

### Software Requerido
- **.NET 8 Runtime** o superior
- **SQL Server 2019** o superior (o SQL Server Express)
- **IIS 10** o superior (para Windows Server)
- **Windows Server 2019** o superior / **Ubuntu 20.04** o superior

### Hardware Mínimo
#### Desarrollo/Testing
- **CPU**: 2 cores
- **RAM**: 4 GB
- **Almacenamiento**: 20 GB
- **Red**: 100 Mbps

#### Producción
- **CPU**: 4+ cores
- **RAM**: 8+ GB  
- **Almacenamiento**: 100+ GB SSD
- **Red**: 1 Gbps

## ??? Configuración de Base de Datos

### Instalación de SQL Server

#### Opción 1: SQL Server Express (Desarrollo)
```powershell
# Descargar e instalar SQL Server Express
Invoke-WebRequest -Uri "https://download.microsoft.com/download/7/f/8/7f8a9c43-8c8a-4f7c-9f92-83c18d96b681/SQL2019-SSEI-Expr.exe" -OutFile "SQLServer2019-Express.exe"
.\SQLServer2019-Express.exe /ACTION=INSTALL /FEATURES=SQLENGINE /INSTANCENAME=SQLEXPRESS /SECURITYMODE=SQL /SAPWD="YourStrongPassword123!" /IACCEPTSQLSERVERLICENSETERMS
```

#### Opción 2: SQL Server Full (Producción)
```sql
-- Configuración recomendada para producción
ALTER DATABASE AdventureWorks2014 SET RECOVERY FULL;
ALTER DATABASE AdventureWorks2014 SET AUTO_CLOSE OFF;
ALTER DATABASE AdventureWorks2014 SET AUTO_SHRINK OFF;
ALTER DATABASE AdventureWorks2014 SET PAGE_VERIFY CHECKSUM;
```

### Restauración de Base de Datos

#### Descarga e Instalación
```powershell
# Descargar base de datos AdventureWorks2014
$url = "https://github.com/Microsoft/sql-server-samples/releases/download/adventureworks/AdventureWorks2014.bak"
Invoke-WebRequest -Uri $url -OutFile "AdventureWorks2014.bak"

# Restaurar base de datos
sqlcmd -S .\SQLEXPRESS -Q "RESTORE DATABASE AdventureWorks2014 FROM DISK = 'C:\AdventureWorks2014.bak' WITH REPLACE"
```

#### Configuración de Usuario de Aplicación
```sql
-- Crear usuario para la aplicación
USE [master]
GO
CREATE LOGIN [AdventureWorksApp] WITH PASSWORD = 'ComplexPassword123!', DEFAULT_DATABASE = [AdventureWorks2014]
GO

USE [AdventureWorks2014]
GO
CREATE USER [AdventureWorksApp] FOR LOGIN [AdventureWorksApp]
GO
ALTER ROLE [db_datareader] ADD MEMBER [AdventureWorksApp]
ALTER ROLE [db_datawriter] ADD MEMBER [AdventureWorksApp]
ALTER ROLE [db_ddladmin] ADD MEMBER [AdventureWorksApp]
GO
```

#### Ejecutar Scripts de Inicialización
```powershell
# Ejecutar stored procedures personalizados
sqlcmd -S .\SQLEXPRESS -d AdventureWorks2014 -i "ScriptsAdventureWorks.Enterprise.sql"
```

## ?? Configuración de Aplicaciones

### Variables de Entorno

#### Desarrollo
```bash
# API
export ASPNETCORE_ENVIRONMENT=Development
export ApiKey=AdventureWorks-API-Key-DEV-2025
export ConnectionStrings__DefaultConnection="Server=(localdb)\\MSSQLLocalDB;Database=AdventureWorks2014;Trusted_Connection=true"

# WebApp
export ASPNETCORE_ENVIRONMENT=Development
export ApiSettings__BaseUrl=https://localhost:5001/api/
export ApiSettings__ApiKey=AdventureWorks-API-Key-DEV-2025
```

#### Producción
```bash
# API
export ASPNETCORE_ENVIRONMENT=Production
export ApiKey=AdventureWorks-API-Key-2025-Enterprise
export ConnectionStrings__DefaultConnection="Server=sql-server;Database=AdventureWorks2014;User Id=AdventureWorksApp;Password=ComplexPassword123!;TrustServerCertificate=true"

# WebApp
export ASPNETCORE_ENVIRONMENT=Production
export ApiSettings__BaseUrl=https://api.adventureworks.com/api/
export ApiSettings__ApiKey=AdventureWorks-API-Key-2025-Enterprise
```

### Archivos de Configuración

#### appsettings.Production.json (API)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=sql-prod-server;Database=AdventureWorks2014;User Id=AdventureWorksApp;Password=${DB_PASSWORD};TrustServerCertificate=true;MultipleActiveResultSets=true"
  },
  "ApiKey": "${API_KEY}",
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Warning"
    },
    "ApplicationInsights": {
      "LogLevel": {
        "Default": "Information"
      }
    }
  },
  "AllowedHosts": "*",
  "ApplicationInsights": {
    "InstrumentationKey": "${APPINSIGHTS_KEY}"
  }
}
```

#### appsettings.Production.json (WebApp)
```json
{
  "ApiSettings": {
    "BaseUrl": "${API_BASE_URL}",
    "ApiKey": "${API_KEY}"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

## ?? Despliegue con Docker

### Dockerfiles

#### API Dockerfile
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["AdventureWorks.Enterprise.Api/AdventureWorks.Enterprise.Api.csproj", "AdventureWorks.Enterprise.Api/"]
RUN dotnet restore "AdventureWorks.Enterprise.Api/AdventureWorks.Enterprise.Api.csproj"

COPY . .
WORKDIR "/src/AdventureWorks.Enterprise.Api"
RUN dotnet build "AdventureWorks.Enterprise.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AdventureWorks.Enterprise.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=60s --retries=3 \
  CMD curl -f http://localhost/health || exit 1

ENTRYPOINT ["dotnet", "AdventureWorks.Enterprise.Api.dll"]
```

#### WebApp Dockerfile
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["AdventureWorks.Enterprise.WebApp/AdventureWorks.Enterprise.WebApp.csproj", "AdventureWorks.Enterprise.WebApp/"]
RUN dotnet restore "AdventureWorks.Enterprise.WebApp/AdventureWorks.Enterprise.WebApp.csproj"

COPY . .
WORKDIR "/src/AdventureWorks.Enterprise.WebApp"
RUN dotnet build "AdventureWorks.Enterprise.WebApp.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AdventureWorks.Enterprise.WebApp.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

HEALTHCHECK --interval=30s --timeout=10s --start-period=60s --retries=3 \
  CMD curl -f http://localhost/health || exit 1

ENTRYPOINT ["dotnet", "AdventureWorks.Enterprise.WebApp.dll"]
```

### Docker Compose

#### docker-compose.yml
```yaml
version: '3.8'

services:
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2019-latest
    environment:
      SA_PASSWORD: "YourStrongPassword123!"
      ACCEPT_EULA: "Y"
    ports:
      - "1433:1433"
    volumes:
      - sqlserver_data:/var/opt/mssql
      - ./database/AdventureWorks2014.bak:/var/opt/mssql/backup/AdventureWorks2014.bak
    healthcheck:
      test: ["CMD-SHELL", "/opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P YourStrongPassword123! -Q 'SELECT 1'"]
      interval: 30s
      timeout: 10s
      retries: 5

  api:
    build:
      context: .
      dockerfile: AdventureWorks.Enterprise.Api/Dockerfile
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__DefaultConnection=Server=sqlserver;Database=AdventureWorks2014;User Id=sa;Password=YourStrongPassword123!;TrustServerCertificate=true
      - ApiKey=AdventureWorks-API-Key-2025-Enterprise
    ports:
      - "5001:80"
    depends_on:
      sqlserver:
        condition: service_healthy
    healthcheck:
      test: ["CMD", "curl", "-f", "http://localhost/health"]
      interval: 30s
      timeout: 10s
      retries: 3

  webapp:
    build:
      context: .
      dockerfile: AdventureWorks.Enterprise.WebApp/Dockerfile
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ApiSettings__BaseUrl=http://api/api/
      - ApiSettings__ApiKey=AdventureWorks-API-Key-2025-Enterprise
    ports:
      - "7001:80"
    depends_on:
      api:
        condition: service_healthy

volumes:
  sqlserver_data:
```

#### Comandos de Despliegue
```bash
# Construir y ejecutar
docker-compose up -d --build

# Ver logs
docker-compose logs -f

# Escalar servicios
docker-compose up -d --scale api=2 --scale webapp=2

# Parar servicios
docker-compose down

# Limpiar volúmenes
docker-compose down -v
```

## ?? Despliegue en Azure

### Azure App Service

#### Configuración con Azure CLI
```bash
# Login y configuración
az login
az account set --subscription "your-subscription-id"

# Crear grupo de recursos
az group create --name rg-adventureworks --location "East US"

# Crear plan de App Service
az appservice plan create --name plan-adventureworks --resource-group rg-adventureworks --sku P1V2 --is-linux

# Crear App Service para API
az webapp create --resource-group rg-adventureworks --plan plan-adventureworks --name adventureworks-api --runtime "DOTNETCORE:8.0"

# Crear App Service para WebApp
az webapp create --resource-group rg-adventureworks --plan plan-adventureworks --name adventureworks-webapp --runtime "DOTNETCORE:8.0"

# Configurar variables de entorno para API
az webapp config appsettings set --resource-group rg-adventureworks --name adventureworks-api --settings \
  ASPNETCORE_ENVIRONMENT=Production \
  ApiKey=AdventureWorks-API-Key-2025-Enterprise \
  ConnectionStrings__DefaultConnection="Server=tcp:sql-server.database.windows.net,1433;Database=AdventureWorks2014;User Id=admin@sql-server;Password=ComplexPassword123!;Encrypt=true;TrustServerCertificate=false;"

# Configurar variables de entorno para WebApp
az webapp config appsettings set --resource-group rg-adventureworks --name adventureworks-webapp --settings \
  ASPNETCORE_ENVIRONMENT=Production \
  ApiSettings__BaseUrl=https://adventureworks-api.azurewebsites.net/api/ \
  ApiSettings__ApiKey=AdventureWorks-API-Key-2025-Enterprise
```

#### Azure SQL Database
```bash
# Crear servidor SQL
az sql server create --name sql-adventureworks --resource-group rg-adventureworks --location "East US" --admin-user sqladmin --admin-password "ComplexPassword123!"

# Crear base de datos
az sql db create --resource-group rg-adventureworks --server sql-adventureworks --name AdventureWorks2014 --service-objective S1

# Configurar firewall
az sql server firewall-rule create --resource-group rg-adventureworks --server sql-adventureworks --name AllowAzureServices --start-ip-address 0.0.0.0 --end-ip-address 0.0.0.0
```

### Despliegue Automatizado

#### GitHub Actions Workflow
```yaml
name: Deploy to Azure

on:
  push:
    branches: [ main ]
  pull_request:
    branches: [ main ]

jobs:
  build-and-deploy:
    runs-on: ubuntu-latest
    
    steps:
    - uses: actions/checkout@v3
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: 8.0.x
        
    - name: Restore dependencies
      run: dotnet restore
      
    - name: Build API
      run: dotnet build AdventureWorks.Enterprise.Api --no-restore -c Release
      
    - name: Build WebApp
      run: dotnet build AdventureWorks.Enterprise.WebApp --no-restore -c Release
      
    - name: Test
      run: dotnet test AdventureWorks.Enterprise.Api.Tests --no-build -c Release --verbosity normal
      
    - name: Publish API
      run: dotnet publish AdventureWorks.Enterprise.Api -c Release -o ./api-publish
      
    - name: Publish WebApp
      run: dotnet publish AdventureWorks.Enterprise.WebApp -c Release -o ./webapp-publish
      
    - name: Deploy API to Azure
      uses: azure/webapps-deploy@v2
      with:
        app-name: 'adventureworks-api'
        slot-name: 'production'
        publish-profile: ${{ secrets.AZURE_API_PUBLISH_PROFILE }}
        package: ./api-publish
        
    - name: Deploy WebApp to Azure
      uses: azure/webapps-deploy@v2
      with:
        app-name: 'adventureworks-webapp'
        slot-name: 'production'
        publish-profile: ${{ secrets.AZURE_WEBAPP_PUBLISH_PROFILE }}
        package: ./webapp-publish
```

## ??? Despliegue en Windows Server (IIS)

### Instalación de Prerrequisitos
```powershell
# Instalar IIS y características necesarias
Enable-WindowsOptionalFeature -Online -FeatureName IIS-WebServerRole, IIS-WebServer, IIS-CommonHttpFeatures, IIS-HttpErrors, IIS-HttpRedirect, IIS-ApplicationDevelopment, IIS-NetFxExtensibility45, IIS-HealthAndDiagnostics, IIS-HttpLogging, IIS-Security, IIS-RequestFiltering, IIS-Performance, IIS-WebServerManagementTools, IIS-ManagementConsole, IIS-IIS6ManagementCompatibility, IIS-Metabase, IIS-ASPNET45

# Instalar .NET 8 Hosting Bundle
Invoke-WebRequest -Uri "https://download.visualstudio.microsoft.com/download/pr/..." -OutFile "dotnet-hosting-8.0-win.exe"
.\dotnet-hosting-8.0-win.exe /quiet
```

### Configuración de Sitios IIS
```powershell
# Crear sitios en IIS
Import-Module WebAdministration

# API Site
New-WebSite -Name "AdventureWorks.API" -Port 80 -HostHeader "api.adventureworks.local" -PhysicalPath "C:\inetpub\wwwroot\AdventureWorks.API"

# WebApp Site
New-WebSite -Name "AdventureWorks.WebApp" -Port 80 -HostHeader "adventureworks.local" -PhysicalPath "C:\inetpub\wwwroot\AdventureWorks.WebApp"

# Configurar Application Pool
New-WebAppPool -Name "AdventureWorks" -Force
Set-ItemProperty -Path "IIS:\AppPools\AdventureWorks" -Name "processModel.identityType" -Value "ApplicationPoolIdentity"
Set-ItemProperty -Path "IIS:\AppPools\AdventureWorks" -Name "managedRuntimeVersion" -Value ""

# Asignar Application Pool
Set-ItemProperty -Path "IIS:\Sites\AdventureWorks.API" -Name "applicationPool" -Value "AdventureWorks"
Set-ItemProperty -Path "IIS:\Sites\AdventureWorks.WebApp" -Name "applicationPool" -Value "AdventureWorks"
```

### Configuración de SSL
```powershell
# Crear certificado auto-firmado para desarrollo
$cert = New-SelfSignedCertificate -DnsName "adventureworks.local", "api.adventureworks.local" -CertStoreLocation "cert:\LocalMachine\My"

# Configurar binding SSL
New-WebBinding -Name "AdventureWorks.API" -IP "*" -Port 443 -Protocol https
New-WebBinding -Name "AdventureWorks.WebApp" -IP "*" -Port 443 -Protocol https

# Asignar certificado
$binding = Get-WebBinding -Name "AdventureWorks.API" -Protocol https
$binding.AddSslCertificate($cert.Thumbprint, "my")
```

## ?? Despliegue en Linux (Ubuntu)

### Instalación de Prerrequisitos
```bash
# Actualizar sistema
sudo apt update && sudo apt upgrade -y

# Instalar .NET 8
wget https://packages.microsoft.com/config/ubuntu/20.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
sudo apt update
sudo apt install -y aspnetcore-runtime-8.0

# Instalar Nginx
sudo apt install -y nginx

# Instalar supervisor para gestión de procesos
sudo apt install -y supervisor
```

### Configuración de Nginx
```nginx
# /etc/nginx/sites-available/adventureworks
server {
    listen 80;
    server_name adventureworks.local;
    return 301 https://$server_name$request_uri;
}

server {
    listen 443 ssl;
    server_name adventureworks.local;

    ssl_certificate /etc/ssl/certs/adventureworks.crt;
    ssl_certificate_key /etc/ssl/private/adventureworks.key;

    location / {
        proxy_pass http://localhost:7001;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}

server {
    listen 443 ssl;
    server_name api.adventureworks.local;

    ssl_certificate /etc/ssl/certs/adventureworks.crt;
    ssl_certificate_key /etc/ssl/private/adventureworks.key;

    location / {
        proxy_pass http://localhost:5001;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

### Configuración de Supervisor
```ini
# /etc/supervisor/conf.d/adventureworks-api.conf
[program:adventureworks-api]
command=/usr/bin/dotnet /var/www/adventureworks-api/AdventureWorks.Enterprise.Api.dll
directory=/var/www/adventureworks-api
autostart=true
autorestart=true
stderr_logfile=/var/log/adventureworks-api.err.log
stdout_logfile=/var/log/adventureworks-api.out.log
environment=ASPNETCORE_ENVIRONMENT=Production,ConnectionStrings__DefaultConnection="Server=localhost;Database=AdventureWorks2014;User Id=adventureworks;Password=password;"
user=www-data
stopsignal=INT
killasgroup=true

# /etc/supervisor/conf.d/adventureworks-webapp.conf
[program:adventureworks-webapp]
command=/usr/bin/dotnet /var/www/adventureworks-webapp/AdventureWorks.Enterprise.WebApp.dll
directory=/var/www/adventureworks-webapp
autostart=true
autorestart=true
stderr_logfile=/var/log/adventureworks-webapp.err.log
stdout_logfile=/var/log/adventureworks-webapp.out.log
environment=ASPNETCORE_ENVIRONMENT=Production,ApiSettings__BaseUrl=https://api.adventureworks.local/api/
user=www-data
stopsignal=INT
killasgroup=true
```

## ?? Monitoreo y Logging

### Application Insights (Azure)
```csharp
// Program.cs - API
builder.Services.AddApplicationInsightsTelemetry();

// Program.cs - WebApp
builder.Services.AddApplicationInsightsTelemetry();
```

### Configuración de Logging
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore.Database.Command": "Warning"
    },
    "ApplicationInsights": {
      "LogLevel": {
        "Default": "Information"
      }
    },
    "Console": {
      "LogLevel": {
        "Default": "Information"
      }
    },
    "File": {
      "LogLevel": {
        "Default": "Information"
      },
      "Path": "/var/log/adventureworks/app-{Date}.log"
    }
  }
}
```

### Health Checks
```csharp
// Program.cs - Configuración de health checks
builder.Services.AddHealthChecks()
    .AddDbContext<AdventureWorksDbContext>()
    .AddUrlGroup(new Uri("https://api.adventureworks.local/health"), "API Health");

app.MapHealthChecks("/health");
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});
```

## ?? Seguridad en Producción

### SSL/TLS Configuration
```bash
# Generar certificado Let's Encrypt
sudo apt install certbot python3-certbot-nginx
sudo certbot --nginx -d adventureworks.local -d api.adventureworks.local
```

### Firewall Configuration
```bash
# Ubuntu UFW
sudo ufw allow 22/tcp    # SSH
sudo ufw allow 80/tcp    # HTTP
sudo ufw allow 443/tcp   # HTTPS
sudo ufw enable

# Windows Firewall
netsh advfirewall firewall add rule name="HTTP" dir=in action=allow protocol=TCP localport=80
netsh advfirewall firewall add rule name="HTTPS" dir=in action=allow protocol=TCP localport=443
```

### Secrets Management
```bash
# Azure Key Vault
az keyvault create --name kv-adventureworks --resource-group rg-adventureworks --location eastus
az keyvault secret set --vault-name kv-adventureworks --name "ConnectionString" --value "Server=..."
az keyvault secret set --vault-name kv-adventureworks --name "ApiKey" --value "AdventureWorks-API-Key-2025-Enterprise"
```

## ?? Optimización de Performance

### Database Optimization
```sql
-- Índices recomendados
CREATE NONCLUSTERED INDEX IX_Employee_LoginId ON [HumanResources].[Employee] ([LoginId]);
CREATE NONCLUSTERED INDEX IX_SalesOrderHeader_CustomerID ON [Sales].[SalesOrderHeader] ([CustomerID]);
CREATE NONCLUSTERED INDEX IX_Product_Name ON [Production].[Product] ([Name]);

-- Estadísticas
UPDATE STATISTICS [HumanResources].[Employee];
UPDATE STATISTICS [Sales].[SalesOrderHeader];
UPDATE STATISTICS [Production].[Product];
```

### Application Performance
```csharp
// Response Caching
builder.Services.AddResponseCaching();
app.UseResponseCaching();

// Memory Caching
builder.Services.AddMemoryCache();

// Compression
builder.Services.AddResponseCompression();
app.UseResponseCompression();
```

## ?? Backup y Recovery

### Database Backup
```sql
-- Backup completo diario
BACKUP DATABASE [AdventureWorks2014] 
TO DISK = 'C:\Backups\AdventureWorks2014_Full.bak'
WITH FORMAT, INIT, COMPRESSION;

-- Backup diferencial cada 6 horas
BACKUP DATABASE [AdventureWorks2014] 
TO DISK = 'C:\Backups\AdventureWorks2014_Diff.bak'
WITH DIFFERENTIAL, COMPRESSION;

-- Backup de log cada 15 minutos
BACKUP LOG [AdventureWorks2014] 
TO DISK = 'C:\Backups\AdventureWorks2014_Log.trn'
WITH COMPRESSION;
```

### Application Backup
```bash
# Script de backup automatizado
#!/bin/bash
DATE=$(date +%Y%m%d_%H%M%S)
BACKUP_DIR="/backups/adventureworks/$DATE"

mkdir -p $BACKUP_DIR

# Backup de aplicación
tar -czf $BACKUP_DIR/webapp.tar.gz /var/www/adventureworks-webapp
tar -czf $BACKUP_DIR/api.tar.gz /var/www/adventureworks-api

# Backup de configuración
cp /etc/nginx/sites-available/adventureworks $BACKUP_DIR/
cp /etc/supervisor/conf.d/adventureworks-*.conf $BACKUP_DIR/

# Limpiar backups antiguos (mantener 7 días)
find /backups/adventureworks -name "*" -mtime +7 -delete
```

## ?? Automatización del Despliegue

### PowerShell Deployment Script
```powershell
param(
    [Parameter(Mandatory=$true)]
    [string]$Environment,
    
    [Parameter(Mandatory=$true)]
    [string]$BuildPath
)

# Configuraciones por ambiente
$environments = @{
    "Development" = @{
        ApiUrl = "https://localhost:5001"
        WebAppUrl = "https://localhost:7001"
        ConnectionString = "Server=(localdb)\MSSQLLocalDB;Database=AdventureWorks2014;Trusted_Connection=true"
    }
    "Production" = @{
        ApiUrl = "https://api.adventureworks.com"
        WebAppUrl = "https://adventureworks.com"
        ConnectionString = "Server=sql-prod;Database=AdventureWorks2014;User Id=app_user;Password=***"
    }
}

$config = $environments[$Environment]

Write-Host "Deploying to $Environment environment..." -ForegroundColor Green

# Stop services
Write-Host "Stopping services..." -ForegroundColor Yellow
Stop-Service -Name "AdventureWorks.API" -ErrorAction SilentlyContinue
Stop-Service -Name "AdventureWorks.WebApp" -ErrorAction SilentlyContinue

# Backup current deployment
Write-Host "Creating backup..." -ForegroundColor Yellow
$backupPath = "C:\Backups\AdventureWorks\$(Get-Date -Format 'yyyyMMdd_HHmmss')"
New-Item -ItemType Directory -Path $backupPath -Force
Copy-Item "C:\inetpub\wwwroot\AdventureWorks.API" $backupPath -Recurse -Force
Copy-Item "C:\inetpub\wwwroot\AdventureWorks.WebApp" $backupPath -Recurse -Force

# Deploy new version
Write-Host "Deploying new version..." -ForegroundColor Yellow
Copy-Item "$BuildPath\api\*" "C:\inetpub\wwwroot\AdventureWorks.API" -Recurse -Force
Copy-Item "$BuildPath\webapp\*" "C:\inetpub\wwwroot\AdventureWorks.WebApp" -Recurse -Force

# Update configuration
Write-Host "Updating configuration..." -ForegroundColor Yellow
# Update appsettings.json files with environment-specific values

# Start services
Write-Host "Starting services..." -ForegroundColor Yellow
Start-Service -Name "AdventureWorks.API"
Start-Service -Name "AdventureWorks.WebApp"

# Health check
Write-Host "Performing health check..." -ForegroundColor Yellow
Start-Sleep -Seconds 30
$apiHealth = Invoke-RestMethod -Uri "$($config.ApiUrl)/health" -Method Get
$webAppHealth = Invoke-RestMethod -Uri "$($config.WebAppUrl)/health" -Method Get

if ($apiHealth -eq "Healthy" -and $webAppHealth -eq "Healthy") {
    Write-Host "Deployment successful!" -ForegroundColor Green
} else {
    Write-Host "Deployment failed health check!" -ForegroundColor Red
    exit 1
}
```

---

**Esta guía debe actualizarse conforme evolucionen las tecnologías y prácticas de despliegue.**