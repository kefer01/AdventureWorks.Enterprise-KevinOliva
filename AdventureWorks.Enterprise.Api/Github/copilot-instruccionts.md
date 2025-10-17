# Programming Standards - [AdventureWorks.Enterprise]

## 1. Naming Conventions
- **C#:** [Official Guide](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/identifier-names)
  - PascalCase for classes, methods, and properties.
  - camelCase for variables and parameters.
- **Visual Basic:** [Official Guide](https://learn.microsoft.com/en-us/dotnet/visual-basic/programming-guide/program-structure/program-structure-and-code-conventions)
  - PascalCase for classes, methods, and properties.
  - camelCase for variables and parameters.
- **JavaScript:**
  - camelCase for variables and functions.
  - PascalCase for classes.
- **HTML:**
  - Descriptive and lowercase names for classes and attributes.
- **SQL:**
  - Names in English, descriptive and uppercase for tables and columns.
  - Clear prefixes for stored procedures (e.g., `usp_` for procedures, `fn_` for functions).

## 2. File Structure
- One file per class, page, or component.
- Separate code into folders by functionality (`Models`, `Services`, `Pages`, `Scripts`, `Views`).
- Use regions to separate public and private methods in C# and VB.
- Keep files under 300 lines whenever possible.

## 3. Comments and Documentation
- Use XML comments in public methods and classes in C# and VB.
- Explain complex logic with inline comments.
- Document endpoints, models, services, and scripts.
- Keep technical documentation up to date.

## 4. Error Handling
- Use try-catch in critical operations and data access (C#, VB, JavaScript).
- Log errors in the corporate log.
- Do not show technical details to the end user.
- Implement custom error pages in web applications.

## 5. Security
- Validate and sanitize all input data (prevent XSS, CSRF, SQL Injection).
- Use DataAnnotations for model validation (C#, VB).
- Implement CSRF protection in web forms.
- Do not expose sensitive information in error messages or the interface.
- Use HTTPS in all environments.
- Manage secrets and credentials with secure tools (Azure Key Vault, Secret Manager).
- Limit permissions and roles in the application.
- Audit and log access and sensitive actions.

## 6. Development Best Practices
- Follow SOLID principles and design patterns.
- Use dependency injection for services.
- Write unit and integration tests.
- Review code through Pull Requests and static analysis.
- Keep dependencies up to date and secure.
- Avoid duplicate code and refactor when necessary.
- Use security analysis tools (SonarQube, GitHub Advanced Security).
- Separate business logic, presentation, and data access.

## 7. Windows Forms Applications
- Separate business logic from the graphical interface.
- Use well-defined events and handlers.
- Validate data on both client and server sides.
- Handle exceptions and show friendly messages.
- Do not store sensitive information on the client.

## 8. Microsoft Web Applications (Razor Pages, MVC, Web API)
- Follow web security best practices.
- Use strongly typed models and validation.
- Implement robust authentication and authorization.
- Protect against common attacks (XSS, CSRF, SQL Injection).
- Use layouts and partial views for reuse.

## 9. Example of C# Class (Secure Razor Page)

## 10. References
- [ASP.NET Core Security Guide](https://learn.microsoft.com/en-us/aspnet/core/security/)
- [Best Practices in Razor Pages](https://learn.microsoft.com/en-us/aspnet/core/razor-pages/?view=aspnetcore-8.0)
- [OWASP Top 10](https://owasp.org/www-project-top-ten/)
- [SQL Server Naming Conventions](https://learn.microsoft.com/en-us/sql/relational-databases/sql-server-object-naming-rules)

---

This document should be reviewed and updated periodically to adapt to new threats and technologies.
