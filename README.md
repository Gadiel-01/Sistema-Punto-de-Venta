# Colmado JRG – Sistema de Punto de Venta

Proyecto final de la asignatura **Desarrollo con .NET** – ITLA (Grupo 1).
Sistema de punto de venta para un **colmado**, hecho en **C# / .NET 10** con **ASP.NET Core MVC**, **Entity Framework Core** y **SQL Server**.

## Integrantes

| # | Nombre |
|---|--------|
| 1 | Gadier De Los Santos Trinidad |
| 2 | Jeycoll Osiris Arriaga Feliz |
| 3 | Rosanny Altagracia Rodriguez Cabrera |

## ¿Qué hace el sistema?

- **Catálogos:** productos, categorías y clientes (crear, editar, ver y eliminar, con validaciones y reglas de eliminación).
- **Ventas:** varias líneas por venta, control de existencia, ITBIS (18 %), cobro con monto recibido y devuelta, transacción única.
- **Facturas:** se generan automáticamente con número correlativo (`FAC-000001`) y tienen vista imprimible con los datos del negocio.
- **Fiados:** ventas a crédito para clientes registrados, estado de cuenta y abonos.
- **Inventario:** entrada de mercancía y anulación de ventas (devuelve el inventario).
- **Inicio:** ventas del día, total por cobrar y productos más vendidos.
- Búsqueda de productos al vender, tablas ordenables y datos del negocio editables.

## Requisitos

- [SDK de .NET 10](https://dotnet.microsoft.com/download) (o Visual Studio 2026)
- SQL Server (Express, Developer o LocalDB) en la misma PC
- Git

## Cómo clonar y ejecutar

1. Clonar el repositorio:

   ```powershell
   git clone https://github.com/Gadiel-01/Sistema-Punto-de-Venta.git
   cd Sistema-Punto-de-Venta
   ```

2. Revisar la cadena de conexión en `src/SistemaPuntoVenta.Web/appsettings.json`. Por defecto usa SQL Server local con autenticación de Windows:

   ```
   Server=localhost;Database=ColmadoPOS;Trusted_Connection=True;TrustServerCertificate=True
   ```

   Si tu instancia tiene otro nombre (por ejemplo `localhost\SQLEXPRESS` o `(localdb)\MSSQLLocalDB`), cambia el valor de `Server`.

3. Ejecutar:

   ```powershell
   dotnet run --project src/SistemaPuntoVenta.Web --launch-profile http
   ```

   O en Visual Studio: abrir `SistemaPuntoVenta.slnx`, elegir `SistemaPuntoVenta.Web` como proyecto de inicio y presionar **F5**.

4. Abrir http://localhost:5265

**No hay que crear la base de datos a mano.** Al iniciar, la aplicación crea la base `ColmadoPOS`, aplica las migraciones y carga los datos iniciales (categorías, productos y el cliente de contado).

### Datos de ejemplo (opcional)

Para que el sistema no se vea vacío (10 categorías, 10 productos y 10 clientes), ejecutar una vez, con la aplicación ya iniciada una vez:

```powershell
sqlcmd -S localhost -E -C -I -d ColmadoPOS -f 65001 -i scripts\datos-de-ejemplo.sql
```

El script se puede repetir sin duplicar datos.

### Si no se puede conectar a SQL Server

- Verifica que el servicio de SQL Server esté iniciado.
- Ajusta `Server` en `appsettings.json` al nombre real de tu instancia.
- Para usar usuario y clave, copia `src/SistemaPuntoVenta.Web/appsettings.Local.example.json` como `appsettings.Local.json` y escribe tu cadena de conexión. Ese archivo está en `.gitignore` y nunca se sube al repositorio.

## Arquitectura (Onion Architecture, 4 proyectos)

| Proyecto | Capa | Depende de |
|----------|------|------------|
| `src/SistemaPuntoVenta.Domain` | Entidades, reglas de negocio e interfaces | Nada |
| `src/SistemaPuntoVenta.Application` | Casos de uso y servicios | Domain |
| `src/SistemaPuntoVenta.Infrastructure` | EF Core, SQL Server, repositorios, migraciones y seed | Application, Domain |
| `src/SistemaPuntoVenta.Web` | Interfaz ASP.NET Core MVC | Application, Infrastructure |

### Inyección de dependencias (tiempos de vida)

| Servicio | Tiempo de vida | Motivo |
|----------|----------------|--------|
| `AppDbContext`, repositorios, `IUnidadDeTrabajo` | Scoped | Una misma unidad de datos por petición web |
| Servicios de Application (`VentaService`, `ProductoService`, etc.) | Transient | Sin estado propio |
| `IRelojSistema`, `OpcionesVenta` | Singleton | Sin estado, compartidos por toda la aplicación |

## Migraciones

```powershell
dotnet tool restore
dotnet ef migrations add NombreDelCambio --project src/SistemaPuntoVenta.Infrastructure --startup-project src/SistemaPuntoVenta.Web
dotnet ef database update --project src/SistemaPuntoVenta.Infrastructure --startup-project src/SistemaPuntoVenta.Web
```

## Contribución de los integrantes

| Integrante | Contribución |
|------------|--------------|
| Gadier De Los Santos Trinidad | Módulo 1 (arquitectura Onion, inyección de dependencias, EF Core, migraciones, seed y base de datos) y Módulo 4 (facturación); diseño de la interfaz, datos del negocio, fiado, anulación, entrada de mercancía y mejoras generales |
| Jeycoll Osiris Arriaga Feliz | Módulo 3: registro de ventas con varios productos, regla de stock, cálculo de totales y transacción única |
| Rosanny Altagracia Rodriguez Cabrera | Módulo 2: CRUD de categorías, clientes y productos, validaciones y reglas de eliminación |
