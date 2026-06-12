# Sistema de Gestión - Taller de Inyectores
## ASP.NET Core 8 MVC | ADO.NET | SQL Server | QuestPDF

---

## Módulos
- Login con nombre de usuario (sin email)
- Roles: Administrador / Usuario
- Clientes
- Mecánicos (solo Admin)
- Catálogo de Inyectores
- Servicios (solo Admin)
- Órdenes de Trabajo
- Recibo de Pago PDF (Efectivo/Yape/Plin/Transferencia + N° operación)
- Reporte Mensual PDF (solo Admin)

---

## Credenciales
| Usuario    | Contraseña | Rol           |
|------------|------------|---------------|
| admin      | admin123   | Administrador |
| user       | user123    | Usuario       |

---

## Permisos por rol
| Módulo       | Admin | Usuario |
|--------------|:-----:|:-------:|
| Clientes     | CRUD  | Solo crear |
| Mecánicos    | CRUD  | No |
| Inyectores   | CRUD  | Solo crear |
| Servicios    | CRUD  | No |
| Órdenes      | Todo  | Todo |
| Recibos      | Todo  | Todo |
| Reportes     | Si   | No |
| Usuarios     | Si   | No |

---

## Pasos para ejecutar

### 1. Base de datos
Ejecutar en SSMS: BaseDatos/TallerInyectores_DB.sql

### 2. Cadena de conexión
Editar TallerInyectores.Web/appsettings.json:
Server=DESKTOP-XXXXXX\SQLEXPRESS;Database=TallerInyectores;...

### 3. Bootstrap local
Copiar a TallerInyectores.Web/wwwroot/:
- css/bootstrap.min.css
- css/bootstrap-icons.css
- js/bootstrap.bundle.min.js

### 4. Ejecutar
Establecer TallerInyectores.Web como proyecto de inicio → F5

### 5. Si no carga el layout
Verificar que _ViewStart.cshtml esté en Views/ (no en Views/Shared/)

---

## Flujo del sistema
1. Login → Órdenes de Trabajo
2. Nueva Orden → seleccionar cliente y mecánico (default: Giancarlo)
3. Agregar inyectores (cantidad default: 4)
4. Agregar servicios (precio se carga automático)
5. Cambiar estado: Pendiente → En Proceso → Terminado
6. Registrar Pago → seleccionar método → N° operación
7. Descargar Recibo PDF
8. Admin: ver Reporte Mensual → Descargar PDF
