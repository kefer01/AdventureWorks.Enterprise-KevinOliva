# ?? Guía de Usuario - AdventureWorks Enterprise

## ?? Introducción

**AdventureWorks Enterprise** es un sistema integral de gestión empresarial que le permite administrar eficientemente los recursos humanos, ventas y producción de su empresa. Esta guía le ayudará a navegar y utilizar todas las funcionalidades del sistema.

## ?? Acceso al Sistema

### Requisitos del Navegador
- **Chrome** 90+ (Recomendado)
- **Firefox** 88+
- **Safari** 14+
- **Edge** 90+

### URL de Acceso
- **Producción**: https://adventureworks.empresa.com
- **Desarrollo**: https://localhost:7001

### Credenciales
El sistema utiliza autenticación automática. No se requieren credenciales adicionales del usuario.

## ?? Navegación Principal

### ?? Dashboard (Página Principal)
Al acceder al sistema, verá el **Dashboard Principal** con:
- **Resumen de empleados** activos por departamento
- **Órdenes de venta** del mes actual
- **Estado del inventario** de productos
- **Accesos rápidos** a las funciones principales

### ??? Estructura del Menú
```
?? Inicio (Dashboard)
?? Recursos Humanos
   ??? ?? Empleados
   ??? ?? Departamentos
?? Ventas
   ??? ?? Clientes  
   ??? ?? Órdenes de Venta
?? Producción
   ??? ?? Productos
   ??? ?? Órdenes de Trabajo
?? Reportes
```

## ?? Módulo de Recursos Humanos

### ?? Gestión de Empleados

#### ? Crear Nuevo Empleado
1. Navegue a **Recursos Humanos > Empleados**
2. Haga clic en el botón **"+ Nuevo"**
3. Complete el formulario con la información requerida:
   - **Información Personal**: Nombre, apellidos, fecha de nacimiento
   - **Datos de Contacto**: Email, teléfono
   - **Información Laboral**: Puesto, departamento, fecha de contratación
4. Haga clic en **"Guardar"**

#### ?? Buscar Empleados
- Use la **barra de búsqueda** para encontrar empleados por:
  - Nombre o apellidos
  - Email
  - Puesto de trabajo
  - Departamento

#### ?? Editar Información de Empleado
1. En la lista de empleados, haga clic en el **icono de lápiz** ??
2. Modifique los campos necesarios
3. Haga clic en **"Guardar"** para confirmar los cambios

#### ??? Ver Detalles Completos
1. Haga clic en el **icono de ojo** ??? para ver información detallada
2. Verá el historial completo del empleado, incluyendo:
   - Cambios de departamento
   - Historial de puestos
   - Información de contacto actual

#### ??? Eliminar Empleado
1. Haga clic en el **icono de papelera** ???
2. Confirme la eliminación en el diálogo de confirmación
3. **?? Nota**: Esta acción no se puede deshacer

### ?? Gestión de Departamentos

#### ? Crear Departamento
1. Navegue a **Recursos Humanos > Departamentos**
2. Haga clic en **"+ Nuevo"**
3. Ingrese:
   - **Nombre del departamento**
   - **Grupo departamental**
4. Haga clic en **"Guardar"**

#### ?? Ver Estadísticas del Departamento
- Cada departamento muestra:
  - **Número total de empleados**
  - **Empleados activos**
  - **Fecha de última modificación**

## ?? Módulo de Ventas

### ?? Gestión de Clientes

#### ? Registrar Nuevo Cliente
1. Vaya a **Ventas > Clientes**
2. Haga clic en **"+ Nuevo"**
3. Complete la información:
   - **Datos personales** (si es persona individual)
   - **Territorio** asignado
   - **Información de contacto**
4. Guarde los cambios

#### ?? Buscar Clientes
Utilice los filtros disponibles:
- **Por nombre** del cliente
- **Por número de cuenta**
- **Por territorio**

### ?? Gestión de Órdenes de Venta

#### ? Crear Nueva Orden de Venta

**Paso 1: Información del Cliente**
1. Navegue a **Ventas > Órdenes de Venta**
2. Haga clic en **"+ Nueva"**
3. **Busque el cliente**:
   - Escriba al menos 2 caracteres del nombre
   - Seleccione el cliente de la lista desplegable
   - El sistema mostrará: Nombre completo y número de cuenta

**Paso 2: Información de la Orden**
1. Configure las fechas:
   - **Fecha de orden** (por defecto: hoy)
   - **Fecha de vencimiento** (por defecto: +7 días)
2. Ajuste valores monetarios:
   - **Impuestos** (Tax)
   - **Envío** (Freight)

**Paso 3: Agregar Productos**
1. En la sección **"Detalles de la Orden"**:
   - **ID del Producto**: Ingrese el número de producto
   - **Cantidad**: Número de unidades
   - **Precio Unitario**: Precio por unidad
   - **Descuento**: Porcentaje de descuento (opcional)
2. Haga clic en **"+ Agregar"**
3. **Repita** para agregar más productos
4. El **subtotal se calcula automáticamente**

**Paso 4: Finalizar**
1. Revise el resumen de la orden
2. Haga clic en **"Guardar"**
3. El sistema creará la orden completa con todos los detalles

#### ??? Ver Detalles de Orden
1. En la lista de órdenes, haga clic en el **icono de ojo** ???
2. Se desplegará automáticamente la vista de detalles con:
   - **Información del cliente**
   - **Tabla detallada de productos** con:
     - Nombre del producto e ID
     - Cantidad y precio unitario
     - Descuentos aplicados
     - Total por línea
   - **Resumen financiero**:
     - Subtotal
     - Impuestos
     - Envío
     - **Total final**
3. Use el botón **"?"** para cerrar la vista de detalles

#### ?? Editar Orden Existente
1. Haga clic en el **icono de lápiz** ??
2. **Limitaciones en edición**:
   - ? Se puede cambiar: fechas, impuestos, envío
   - ? No se puede cambiar: cliente, productos
3. Guarde los cambios

## ?? Módulo de Producción

### ?? Gestión de Productos

#### ? Crear Nuevo Producto
1. Vaya a **Producción > Productos**
2. Haga clic en **"+ Nuevo"**
3. Complete la información:
   - **Nombre del producto**
   - **Número de producto** (código único)
   - **Color**
   - **Precio de lista**
   - **Nivel de stock mínimo**
4. Guarde el producto

#### ?? Buscar Productos
- **Por nombre** del producto
- **Por número de producto**
- **Por categoría**
- **Por color**

#### ?? Gestión de Precios
1. Edite el producto deseado
2. Modifique el **"Precio de lista"**
3. El cambio será efectivo inmediatamente

### ?? Gestión de Órdenes de Trabajo

#### ? Crear Orden de Trabajo
1. Navegue a **Producción > Órdenes de Trabajo**
2. Haga clic en **"+ Nueva"**
3. Configure:
   - **Producto** a fabricar
   - **Cantidad** requerida
   - **Fecha de inicio**
   - **Fecha de vencimiento**
4. Guarde la orden

#### ?? Seguimiento de Estado
Las órdenes de trabajo muestran diferentes estados:
- ?? **Pendiente**: No iniciada
- ?? **En Proceso**: En fabricación
- ?? **Completada**: Terminada
- ?? **Cancelada**: Anulada

## ?? Módulo de Reportes

### ?? Tipos de Reportes Disponibles

#### ?? Reportes de Recursos Humanos
- **Empleados por Antigüedad**: Lista de empleados con más tiempo en su departamento actual
- **Distribución por Departamento**: Gráfico de empleados por área

#### ?? Reportes de Ventas
- **Top 10 Productos Más Vendidos**: Ranking de productos por volumen de ventas
- **Rendimiento por Territorio**: Análisis de ventas por región geográfica
- **Tendencias de Ventas**: Evolución mensual de las ventas

#### ?? Reportes de Producción
- **Productos con Bajo Inventario**: Lista de productos que requieren reposición
- **Estado de Órdenes de Trabajo**: Resumen del estado de producción
- **Análisis de Productividad**: Métricas de eficiencia de producción

### ?? Visualización de Reportes
1. Navegue a **Reportes**
2. Seleccione la **categoría** de reporte deseada
3. Haga clic en **"Generar Reporte"**
4. Los resultados se mostrarán en:
   - **Tablas** con datos detallados
   - **Gráficos** para visualización rápida
   - **Métricas resumidas** en cards

## ?? Sistema de Notificaciones

### Tipos de Notificaciones
El sistema utiliza **notificaciones toast** en la esquina superior derecha:

- ?? **Éxito**: Operaciones completadas correctamente
- ?? **Información**: Mensajes informativos
- ?? **Advertencia**: Situaciones que requieren atención
- ?? **Error**: Problemas que impiden completar la operación

### Ejemplos de Mensajes
- ? "Empleado creado exitosamente"
- ?? "Datos actualizados"
- ?? "Complete todos los campos requeridos"
- ? "Error de conexión con el servidor"

## ?? Atajos de Teclado

### Navegación General
- **Ctrl + Home**: Ir al Dashboard
- **Ctrl + 1**: Módulo de Recursos Humanos
- **Ctrl + 2**: Módulo de Ventas
- **Ctrl + 3**: Módulo de Producción
- **Ctrl + 4**: Reportes

### Operaciones Comunes
- **Ctrl + N**: Crear nuevo registro
- **Ctrl + S**: Guardar cambios
- **Esc**: Cancelar operación actual
- **Ctrl + F**: Enfocar barra de búsqueda

## ?? Uso en Dispositivos Móviles

### Características Móviles
- **Diseño responsivo**: Se adapta automáticamente al tamaño de pantalla
- **Menú hamburguesa**: Navegación optimizada para móviles
- **Formularios táctiles**: Campos optimizados para entrada táctil
- **Tablas deslizables**: Navegación horizontal en tablas grandes

### Limitaciones en Móviles
- **Reportes complejos**: Mejor visualización en desktop
- **Formularios extensos**: Experiencia optimizada en tablet o desktop
- **Edición masiva**: Recomendada en pantallas grandes

## ? Preguntas Frecuentes (FAQ)

### ? ¿Cómo puedo buscar un empleado específico?
**R:** Use la barra de búsqueda en la página de Empleados. Puede buscar por nombre, apellido, email o puesto de trabajo.

### ? ¿Puedo eliminar una orden de venta después de crearla?
**R:** Sí, puede eliminar órdenes usando el botón de papelera, pero confirme que no afecte otros procesos empresariales.

### ? ¿Cómo agrego múltiples productos a una orden?
**R:** En el formulario de nueva orden, use la sección "Detalles de la Orden" para agregar productos uno por uno. El sistema calculará automáticamente los totales.

### ? ¿Los reportes se actualizan en tiempo real?
**R:** Los reportes muestran datos actualizados al momento de generarlos. Para datos más recientes, genere el reporte nuevamente.

### ? ¿Qué hago si encuentro un error en el sistema?
**R:** Si aparece un mensaje de error, anote el mensaje exacto y contacte al administrador del sistema. La mayoría de errores se resuelven refrescando la página.

## ?? Soporte Técnico

### Canales de Soporte
- **Email**: soporte@adventureworks.com
- **Teléfono**: +1 (555) 123-4567
- **Chat en línea**: Disponible en horario laboral
- **Portal de tickets**: support.adventureworks.com

### Información a Proporcionar
Cuando reporte un problema, incluya:
1. **Descripción detallada** del problema
2. **Pasos** que llevaron al error
3. **Navegador** y versión utilizada
4. **Captura de pantalla** del error (si es posible)
5. **Hora aproximada** cuando ocurrió el problema

---

**¡Esperamos que esta guía le ayude a aprovechar al máximo AdventureWorks Enterprise! ??**