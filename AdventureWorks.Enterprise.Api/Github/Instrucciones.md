Vamos a construir una Aplicacion completa Full Stack usando .NET 8 y Blazor Web Server.
--Backend
1. Definamos primero el backend el cual va a estar en el proyecto AdventureWorks.Enterprise.Api y con el Contexto BBDD 
de las entidades que se encuentran en el archivo ContextoBD.sql, en él encontrarás los CREATE TABLE de los modulos 
HUMAN RESOURCES, SALES Y PRODUCTION que utilizaremos para nuestro backend, leeleo y crea las entidades en una 
carpeta llamada Data y crea el DbContext de manera incremental.
2. Crea los Controllers de las entidades que creaste en el paso anterior, asegurate de que tengan los métodos CRUD
asi como los métodos necesarios para como busqueda por nombre, por Id que seran utilizados por el frontend.
3. Asegurate de que se establezca un metodo de autenticacion por API Key (X-API-Key) para proteger los endpoints de la API. 
Con su respectivo middleware.
4. Actualiza los archivos necesarios para que la aplicacion pueda correr sin problemas, como el appsettings.json, el Program.cs
5. Consultas avanzadas SQL: Genera y optimiza Stored Procedures en el archivo #ScriptsAdventureWorks.Enterprise.sql para consultas 
complejas para reporteria e integralos en los controllers que creaste en el paso 2. Los stored procedures deben incluir:
   - RRHH (Human Resources): Empleados con mas tiempo en su departamento actual.
   - Ventas (Sales): El top 10 de productos mas vendidos. 
   - Producción (Production): Listado de productos con bajo inventario (ej. cantidad menor a 10).
Instala las dependencias necesarias para trabajar con Entity Framework Core y SQL Server.
-- Fin backend

-- Frontend
Toma el rol de un desarrollador frontend con experiencia en desarrollo en tecnologias microsoft y experto en Blazor ya que vamos a construir ahora el Frontend de la 
aplicación el cual va a estar en el proyecto AdventureWorks.Enterprise.WebApp y utilizaremos Blazor Web Server.
La interfaz de usuario debe ser cohesiva para los tres modulos trabajados en el backend. Utiliza Bootstrap para que la experiencia UI/UX sea la mejor.
Vamos a asegurar que la aplicacion tenga las siguientes funcionalidades:
	- Activa el @rendermode=RenderMode.InteractiveServer en el archivo app.razor.
	- Utiliza iconos y estilos consistentes en toda la aplicación para mejorar la experiencia del usuario.
	- Crea las carpetas Services y Models en el proyecto Blazor Web Server. Dentro de la carpeta Models, crea las clases necesarias que representen las entidades del backend.
		Dentro de la carpeta Services, crea servicios para consumir los endpoints del backend utilizando HttpClient.
	- Crea las páginas necesarias para cada uno de los módulos (Human Resources, Sales, Production) utilizando componentes de Blazor. Asi tambien como la pagina de reportes.
	- Asegúrate de que cada página tenga formularios para crear, actualizar y eliminar registros, así como tablas con paginación para listar los datos.
	- Implementa la navegación entre las diferentes páginas de la aplicación utilizando el componente NavMenu de Blazor.
	- Configura la autenticación en el frontend para que todas las solicitudes a la API incluyan el header `X-API-Key` con la clave correspondiente.
	- Asegúrate de que el frontend consuma correctamente los endpoints del backend y maneje los errores de manera adecuada.
	- Actualiza los archivos necesarios para que la aplicación pueda correr sin problemas, como el appsettings.json, el Program.cs y el MainLayout.razor.
	- Instala las dependencias necesarias para trabajar con Blazor y consumir APIs REST.
	- Prueba la aplicación completa para asegurarte de que todas las funcionalidades estén operativas y que la integración entre el frontend y el backend funcione correctamente.
	- Documenta cualquier configuración adicional o pasos necesarios para desplegar la aplicación en un entorno de producción.
