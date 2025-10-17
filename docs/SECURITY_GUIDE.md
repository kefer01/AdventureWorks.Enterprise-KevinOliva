# ?? Guía de Seguridad - AdventureWorks Enterprise

## ?? Introducción

Esta guía establece las políticas, estándares y mejores prácticas de seguridad para **AdventureWorks Enterprise**. Cubre todos los aspectos de seguridad desde el desarrollo hasta la producción.

## ?? Objetivos de Seguridad

### Principios Fundamentales
- **Confidencialidad**: Protección de datos sensibles
- **Integridad**: Garantizar la exactitud de los datos
- **Disponibilidad**: Asegurar acceso continuo al sistema
- **Autenticación**: Verificar identidad de usuarios y sistemas
- **Autorización**: Control de acceso basado en permisos
- **Auditoría**: Registro y monitoreo de actividades

### Clasificación de Datos
| Nivel | Tipo de Datos | Ejemplos | Controles |
|-------|---------------|----------|-----------|
| **Público** | Información general | Documentación pública | Básicos |
| **Interno** | Datos operacionales | Productos, categorías | Estándar |
| **Confidencial** | Datos de empleados | Información personal, salarios | Avanzados |
| **Restringido** | Datos críticos | Datos financieros, secretos comerciales | Máximo |

## ?? Autenticación y Autorización

### API Key Authentication

#### Implementación del Middleware
```csharp
public class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ApiKeyMiddleware> _logger;

    public ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration, ILogger<ApiKeyMiddleware> logger)
    {
        _next = next;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Endpoints que no requieren autenticación
        var publicPaths = new[] { "/swagger", "/health", "/favicon.ico" };
        
        if (publicPaths.Any(path => context.Request.Path.StartsWithSegments(path)))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue("X-API-Key", out var extractedApiKey))
        {
            _logger.LogWarning("API Key missing from request. IP: {IP}, Path: {Path}", 
                context.Connection.RemoteIpAddress, context.Request.Path);
            
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("API Key was not provided");
            return;
        }

        var configApiKey = _configuration.GetValue<string>("ApiKey");
        
        if (!IsValidApiKey(extractedApiKey, configApiKey))
        {
            _logger.LogWarning("Invalid API Key provided. IP: {IP}, Path: {Path}, Key: {Key}", 
                context.Connection.RemoteIpAddress, context.Request.Path, 
                MaskApiKey(extractedApiKey));
            
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Unauthorized client");
            return;
        }

        _logger.LogInformation("Valid API Key provided. IP: {IP}, Path: {Path}", 
            context.Connection.RemoteIpAddress, context.Request.Path);

        await _next(context);
    }

    private static bool IsValidApiKey(string providedKey, string configKey)
    {
        // Comparación con tiempo constante para prevenir timing attacks
        if (string.IsNullOrEmpty(providedKey) || string.IsNullOrEmpty(configKey))
            return false;

        if (providedKey.Length != configKey.Length)
            return false;

        var result = 0;
        for (int i = 0; i < providedKey.Length; i++)
        {
            result |= providedKey[i] ^ configKey[i];
        }

        return result == 0;
    }

    private static string MaskApiKey(string apiKey)
    {
        if (string.IsNullOrEmpty(apiKey) || apiKey.Length < 8)
            return "***";
        
        return apiKey.Substring(0, 4) + "***" + apiKey.Substring(apiKey.Length - 4);
    }
}
```

#### Configuración Segura de API Keys
```json
{
  "ApiKeys": {
    "Development": "AdventureWorks-API-Key-DEV-2025",
    "Staging": "AdventureWorks-API-Key-STG-2025", 
    "Production": "AdventureWorks-API-Key-2025-Enterprise"
  },
  "ApiKeySettings": {
    "RequireHttps": true,
    "ValidateIpWhitelist": true,
    "LogFailedAttempts": true,
    "RateLimitPerMinute": 100
  }
}
```

### Rate Limiting
```csharp
public class RateLimitMiddleware
{
    private readonly RequestDelegate _next;
    private readonly MemoryCache _cache;
    private readonly IConfiguration _configuration;

    public RateLimitMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        _next = next;
        _cache = new MemoryCache(new MemoryCacheOptions());
        _configuration = configuration;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var clientId = GetClientIdentifier(context);
        var limit = _configuration.GetValue<int>("RateLimit:RequestsPerMinute", 100);
        
        var cacheKey = $"rate_limit_{clientId}_{DateTime.UtcNow:yyyyMMddhhmm}";
        
        if (_cache.TryGetValue(cacheKey, out int requestCount))
        {
            if (requestCount >= limit)
            {
                context.Response.StatusCode = 429; // Too Many Requests
                await context.Response.WriteAsync("Rate limit exceeded");
                return;
            }
            _cache.Set(cacheKey, requestCount + 1, TimeSpan.FromMinutes(1));
        }
        else
        {
            _cache.Set(cacheKey, 1, TimeSpan.FromMinutes(1));
        }

        await _next(context);
    }

    private string GetClientIdentifier(HttpContext context)
    {
        // Combinar IP y API Key para identificar cliente único
        var apiKey = context.Request.Headers["X-API-Key"].FirstOrDefault();
        var ip = context.Connection.RemoteIpAddress?.ToString();
        return $"{ip}_{apiKey?.GetHashCode()}";
    }
}
```

## ??? Validación de Entrada

### Data Annotations
```csharp
public class EmployeeCreateDto
{
    [Required(ErrorMessage = "National ID Number is required")]
    [StringLength(15, MinimumLength = 5, ErrorMessage = "National ID must be between 5 and 15 characters")]
    [RegularExpression(@"^[A-Z0-9-]+$", ErrorMessage = "National ID can only contain letters, numbers, and hyphens")]
    public string NationalIdNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Login ID is required")]
    [StringLength(256, ErrorMessage = "Login ID cannot exceed 256 characters")]
    [EmailAddress(ErrorMessage = "Login ID must be a valid email format")]
    public string LoginId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Job Title is required")]
    [StringLength(50, ErrorMessage = "Job Title cannot exceed 50 characters")]
    [RegularExpression(@"^[a-zA-Z\s\-\.]+$", ErrorMessage = "Job Title contains invalid characters")]
    public string JobTitle { get; set; } = string.Empty;

    [Required(ErrorMessage = "Birth Date is required")]
    [DataType(DataType.Date)]
    [BirthDateValidation(MinAge = 18, MaxAge = 65)]
    public DateTime BirthDate { get; set; }
}

// Custom validation attribute
public class BirthDateValidationAttribute : ValidationAttribute
{
    public int MinAge { get; set; } = 18;
    public int MaxAge { get; set; } = 65;

    public override bool IsValid(object? value)
    {
        if (value is DateTime birthDate)
        {
            var age = DateTime.Today.Year - birthDate.Year;
            if (birthDate > DateTime.Today.AddYears(-age)) age--;
            
            return age >= MinAge && age <= MaxAge;
        }
        return false;
    }

    public override string FormatErrorMessage(string name)
    {
        return $"{name} must indicate an age between {MinAge} and {MaxAge} years.";
    }
}
```

### Input Sanitization
```csharp
public static class InputSanitizer
{
    public static string SanitizeString(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        // Remover caracteres potencialmente peligrosos
        var dangerous = new[] { "<", ">", "&", "\"", "'", "/", "\\", ";", "(", ")", "{", "}" };
        var sanitized = input;
        
        foreach (var character in dangerous)
        {
            sanitized = sanitized.Replace(character, "");
        }

        // Limitar longitud
        return sanitized.Length > 1000 ? sanitized.Substring(0, 1000) : sanitized;
    }

    public static string SanitizeHtml(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        // Usar HtmlEncoder para escape de HTML
        return HtmlEncoder.Default.Encode(input);
    }

    public static string SanitizeSql(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        // Remover caracteres SQL peligrosos
        var sqlDangerous = new[] { "'", "\"", ";", "--", "/*", "*/", "xp_", "sp_" };
        var sanitized = input;
        
        foreach (var pattern in sqlDangerous)
        {
            sanitized = sanitized.Replace(pattern, "", StringComparison.OrdinalIgnoreCase);
        }

        return sanitized;
    }
}
```

## ?? Protección contra Ataques

### SQL Injection Prevention
```csharp
// ? CORRECTO - Usando Entity Framework (parametrizado automáticamente)
public async Task<IEnumerable<Employee>> SearchEmployeesAsync(string searchTerm)
{
    return await _context.Employees
        .Where(e => e.JobTitle.Contains(searchTerm) || 
                   e.LoginId.Contains(searchTerm))
        .ToListAsync();
}

// ? CORRECTO - Raw SQL con parámetros
public async Task<IEnumerable<Employee>> SearchEmployeesRawAsync(string searchTerm)
{
    return await _context.Employees
        .FromSqlRaw("SELECT * FROM Employees WHERE JobTitle LIKE {0} OR LoginId LIKE {0}", 
                   $"%{searchTerm}%")
        .ToListAsync();
}

// ? INCORRECTO - Concatenación de strings (vulnerable)
public async Task<IEnumerable<Employee>> SearchEmployeesUnsafeAsync(string searchTerm)
{
    // ¡NUNCA HACER ESTO!
    var sql = $"SELECT * FROM Employees WHERE JobTitle LIKE '%{searchTerm}%'";
    return await _context.Employees.FromSqlRaw(sql).ToListAsync();
}
```

### XSS Prevention
```csharp
// Blazor - Encoding automático
@{
    var userInput = "Hola <script>alert('XSS')</script>";
}

<!-- ? SEGURO - Blazor escapa automáticamente -->
<p>@userInput</p>

<!-- ? SEGURO - Escape manual si es necesario -->
<p>@Html.Raw(HtmlEncoder.Default.Encode(userInput))</p>

<!-- ? PELIGROSO - HTML crudo sin escape -->
<p>@Html.Raw(userInput)</p>
```

### CSRF Protection
```csharp
// Program.cs - Configuración de protección CSRF
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.SuppressXFrameOptionsHeader = false;
});

// En formularios Blazor
<form method="post">
    <AntiforgeryToken />
    <!-- Campos del formulario -->
</form>
```

### CORS Configuration
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("ProductionPolicy", policy =>
    {
        policy.WithOrigins("https://adventureworks.com", "https://app.adventureworks.com")
              .WithHeaders("Content-Type", "X-API-Key")
              .WithMethods("GET", "POST", "PUT", "DELETE")
              .AllowCredentials();
    });

    options.AddPolicy("DevelopmentPolicy", policy =>
    {
        policy.WithOrigins("https://localhost:7001", "https://localhost:5001")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Aplicar política según el ambiente
if (app.Environment.IsDevelopment())
{
    app.UseCors("DevelopmentPolicy");
}
else
{
    app.UseCors("ProductionPolicy");
}
```

## ?? Manejo Seguro de Datos

### Encriptación de Datos Sensibles
```csharp
public class DataEncryption
{
    private readonly byte[] _key;
    private readonly byte[] _iv;

    public DataEncryption(IConfiguration configuration)
    {
        _key = Convert.FromBase64String(configuration["Encryption:Key"]);
        _iv = Convert.FromBase64String(configuration["Encryption:IV"]);
    }

    public string Encrypt(string plainText)
    {
        if (string.IsNullOrEmpty(plainText))
            return string.Empty;

        using var aes = Aes.Create();
        aes.Key = _key;
        aes.IV = _iv;

        using var encryptor = aes.CreateEncryptor();
        using var ms = new MemoryStream();
        using var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write);
        using var writer = new StreamWriter(cs);
        
        writer.Write(plainText);
        writer.Flush();
        cs.FlushFinalBlock();
        
        return Convert.ToBase64String(ms.ToArray());
    }

    public string Decrypt(string cipherText)
    {
        if (string.IsNullOrEmpty(cipherText))
            return string.Empty;

        using var aes = Aes.Create();
        aes.Key = _key;
        aes.IV = _iv;

        using var decryptor = aes.CreateDecryptor();
        using var ms = new MemoryStream(Convert.FromBase64String(cipherText));
        using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
        using var reader = new StreamReader(cs);
        
        return reader.ReadToEnd();
    }
}
```

### Hashing de Passwords
```csharp
public class PasswordHasher
{
    private const int SaltSize = 32;
    private const int HashSize = 32;
    private const int Iterations = 10000;

    public static string HashPassword(string password)
    {
        // Generar salt aleatorio
        using var rng = RandomNumberGenerator.Create();
        var salt = new byte[SaltSize];
        rng.GetBytes(salt);

        // Generar hash
        using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
        var hash = pbkdf2.GetBytes(HashSize);

        // Combinar salt y hash
        var hashBytes = new byte[SaltSize + HashSize];
        Array.Copy(salt, 0, hashBytes, 0, SaltSize);
        Array.Copy(hash, 0, hashBytes, SaltSize, HashSize);

        return Convert.ToBase64String(hashBytes);
    }

    public static bool VerifyPassword(string password, string hashedPassword)
    {
        var hashBytes = Convert.FromBase64String(hashedPassword);
        
        // Extraer salt
        var salt = new byte[SaltSize];
        Array.Copy(hashBytes, 0, salt, 0, SaltSize);

        // Extraer hash
        var hash = new byte[HashSize];
        Array.Copy(hashBytes, SaltSize, hash, 0, HashSize);

        // Verificar password
        using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
        var testHash = pbkdf2.GetBytes(HashSize);

        return SlowEquals(hash, testHash);
    }

    private static bool SlowEquals(byte[] a, byte[] b)
    {
        if (a.Length != b.Length)
            return false;

        var diff = 0;
        for (int i = 0; i < a.Length; i++)
        {
            diff |= a[i] ^ b[i];
        }

        return diff == 0;
    }
}
```

## ?? Logging y Auditoría

### Security Logging
```csharp
public class SecurityLogger
{
    private readonly ILogger<SecurityLogger> _logger;

    public SecurityLogger(ILogger<SecurityLogger> logger)
    {
        _logger = logger;
    }

    public void LogAuthenticationSuccess(string clientId, string endpoint)
    {
        _logger.LogInformation("Authentication successful. Client: {ClientId}, Endpoint: {Endpoint}, Time: {Time}",
            clientId, endpoint, DateTime.UtcNow);
    }

    public void LogAuthenticationFailure(string clientId, string endpoint, string reason)
    {
        _logger.LogWarning("Authentication failed. Client: {ClientId}, Endpoint: {Endpoint}, Reason: {Reason}, Time: {Time}",
            clientId, endpoint, reason, DateTime.UtcNow);
    }

    public void LogSuspiciousActivity(string clientId, string activity, string details)
    {
        _logger.LogError("Suspicious activity detected. Client: {ClientId}, Activity: {Activity}, Details: {Details}, Time: {Time}",
            clientId, activity, details, DateTime.UtcNow);
    }

    public void LogDataAccess(string userId, string dataType, string operation)
    {
        _logger.LogInformation("Data access. User: {UserId}, DataType: {DataType}, Operation: {Operation}, Time: {Time}",
            userId, dataType, operation, DateTime.UtcNow);
    }
}
```

### Audit Trail
```csharp
public class AuditEntry
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public DateTime Timestamp { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public string UserAgent { get; set; } = string.Empty;
}

public class AuditMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IServiceProvider _serviceProvider;

    public AuditMiddleware(RequestDelegate next, IServiceProvider serviceProvider)
    {
        _next = next;
        _serviceProvider = serviceProvider;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var originalBodyStream = context.Response.Body;

        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        await _next(context);

        // Log audit trail for POST, PUT, DELETE operations
        if (context.Request.Method != "GET" && context.Response.StatusCode < 400)
        {
            using var scope = _serviceProvider.CreateScope();
            var auditService = scope.ServiceProvider.GetRequiredService<IAuditService>();
            
            await auditService.LogAsync(new AuditEntry
            {
                UserId = GetUserId(context),
                Action = context.Request.Method,
                EntityType = GetEntityType(context.Request.Path),
                EntityId = GetEntityId(context.Request.Path),
                Timestamp = DateTime.UtcNow,
                IpAddress = context.Connection.RemoteIpAddress?.ToString() ?? "",
                UserAgent = context.Request.Headers["User-Agent"].FirstOrDefault() ?? ""
            });
        }

        responseBody.Seek(0, SeekOrigin.Begin);
        await responseBody.CopyToAsync(originalBodyStream);
    }
}
```

## ?? Configuración de Seguridad

### HTTPS Configuration
```csharp
// Program.cs - Forzar HTTPS
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
    app.UseHsts();
}

// HSTS Headers
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("Strict-Transport-Security", "max-age=31536000; includeSubDomains");
    context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Add("X-Frame-Options", "DENY");
    context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
    context.Response.Headers.Add("Referrer-Policy", "strict-origin-when-cross-origin");
    
    await next();
});
```

### Security Headers
```csharp
public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Content Security Policy
        context.Response.Headers.Add("Content-Security-Policy", 
            "default-src 'self'; script-src 'self' 'unsafe-inline'; style-src 'self' 'unsafe-inline'; img-src 'self' data: https:;");

        // Remove server information
        context.Response.Headers.Remove("Server");
        context.Response.Headers.Add("Server", "AdventureWorks");

        // Security headers
        context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
        context.Response.Headers.Add("X-Frame-Options", "DENY");
        context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
        context.Response.Headers.Add("Referrer-Policy", "strict-origin-when-cross-origin");

        await _next(context);
    }
}
```

## ??? Herramientas de Seguridad

### Dependency Scanning
```bash
# Escaneo de vulnerabilidades en dependencias
dotnet list package --vulnerable --include-transitive

# Audit de seguridad con herramientas externas
dotnet tool install --global security-scan
security-scan ./AdventureWorks.Enterprise.sln
```

### Static Analysis
```xml
<!-- .editorconfig - Reglas de seguridad -->
[*.cs]
# Security rules
dotnet_analyzer_rule.CA2100.severity = error  # Review SQL queries for security vulnerabilities
dotnet_analyzer_rule.CA2119.severity = error  # Seal methods that satisfy private interfaces
dotnet_analyzer_rule.CA2153.severity = error  # Do Not Catch Corrupted State Exceptions
dotnet_analyzer_rule.CA3001.severity = warning # Review code for SQL injection vulnerabilities
dotnet_analyzer_rule.CA3003.severity = warning # Review code for file path injection vulnerabilities
dotnet_analyzer_rule.CA3006.severity = warning # Review code for process command injection vulnerabilities
```

### Penetration Testing Checklist
```markdown
## Security Testing Checklist

### Authentication & Authorization
- [ ] Test API key validation
- [ ] Test rate limiting
- [ ] Test session management
- [ ] Test privilege escalation

### Input Validation
- [ ] Test SQL injection
- [ ] Test XSS attacks
- [ ] Test command injection
- [ ] Test path traversal

### Data Protection
- [ ] Test data encryption at rest
- [ ] Test data encryption in transit
- [ ] Test sensitive data exposure
- [ ] Test secure configuration

### Network Security
- [ ] Test HTTPS implementation
- [ ] Test certificate validation
- [ ] Test network segmentation
- [ ] Test firewall rules
```

## ?? Monitoreo de Seguridad

### Security Metrics
```csharp
public class SecurityMetrics
{
    private readonly IMetricsCollector _metrics;

    public SecurityMetrics(IMetricsCollector metrics)
    {
        _metrics = metrics;
    }

    public void RecordAuthenticationAttempt(bool successful)
    {
        _metrics.Counter("auth_attempts_total")
               .WithTag("result", successful ? "success" : "failure")
               .Increment();
    }

    public void RecordSuspiciousActivity(string activityType)
    {
        _metrics.Counter("suspicious_activity_total")
               .WithTag("type", activityType)
               .Increment();
    }

    public void RecordRateLimitHit(string clientId)
    {
        _metrics.Counter("rate_limit_hits_total")
               .WithTag("client", clientId)
               .Increment();
    }
}
```

### Alerting Rules
```yaml
# Prometheus alerting rules
groups:
  - name: security
    rules:
      - alert: HighFailedAuthRate
        expr: rate(auth_attempts_total{result="failure"}[5m]) > 10
        for: 2m
        labels:
          severity: warning
        annotations:
          summary: "High authentication failure rate detected"

      - alert: SuspiciousActivity
        expr: rate(suspicious_activity_total[5m]) > 5
        for: 1m
        labels:
          severity: critical
        annotations:
          summary: "Suspicious activity detected"

      - alert: RateLimitExceeded
        expr: rate(rate_limit_hits_total[5m]) > 50
        for: 5m
        labels:
          severity: warning
        annotations:
          summary: "Rate limit frequently exceeded"
```

## ?? Respuesta a Incidentes

### Incident Response Plan
```markdown
## Security Incident Response

### Phase 1: Detection & Analysis
1. Monitor security alerts and logs
2. Validate the incident
3. Determine scope and impact
4. Classify incident severity

### Phase 2: Containment
1. Isolate affected systems
2. Preserve evidence
3. Implement temporary fixes
4. Document actions taken

### Phase 3: Eradication & Recovery
1. Remove threats from systems
2. Apply security patches
3. Restore systems from clean backups
4. Monitor for reoccurrence

### Phase 4: Post-Incident
1. Document lessons learned
2. Update security procedures
3. Conduct security training
4. Implement additional controls
```

### Emergency Contacts
```json
{
  "SecurityTeam": {
    "Primary": "security@adventureworks.com",
    "Phone": "+1-555-SEC-TEAM",
    "OnCall": "security-oncall@adventureworks.com"
  },
  "SystemAdministrators": {
    "Primary": "sysadmin@adventureworks.com",
    "Emergency": "+1-555-SYS-ADMIN"
  },
  "Management": {
    "CISO": "ciso@adventureworks.com",
    "CTO": "cto@adventureworks.com"
  }
}
```

---

**Esta guía de seguridad debe revisarse y actualizarse regularmente para mantener la protección contra amenazas emergentes.**