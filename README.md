# Sistema de Punto de Venta – ITLA

Proyecto final de la asignatura **Desarrollo con .NET** – ITLA.
Sistema de Punto de Venta desarrollado en **C#**.

> **Estado:** Módulo 1 (arquitectura e infraestructura) implementado. Módulos 2, 3 y 4 pendientes.

---

## Descripción general

Sistema de Punto de Venta orientado a un **colmado**, que permitirá gestionar catálogos (categorías, clientes y productos), registrar ventas con varios productos y generar la factura correspondiente. El detalle de diseño y alcance será acordado por los cuatro integrantes y documentado aquí.

## Tecnologías previstas

- C# / .NET
- Entity Framework Core
- SQL Server
- ASP.NET Core MVC
- Visual Studio Community
- Git / GitHub

## Integrantes del equipo

| # | Nombre | Usuario de GitHub |
|---|--------|-------------------|
| 1 | _(Rosanny)_ | _(Rosanny_W)_ |
| 2 | _(Gadier)_ | _(Gadiel_01)_ |
| 3 | _(Jeycoll)_ | _(jcollcortez)_ | 


## Requisitos de la rúbrica (35 puntos)

### Módulo 1 – Arquitectura e infraestructura (7.5 pts)
- Onion Architecture organizada en cuatro proyectos.
- Inyección de dependencias con tiempos de vida adecuados.
- Entity Framework Core.
- Relaciones entre entidades.
- Migraciones.
- Seed de datos.
- Base de datos SQL Server funcionando.

### Módulo 2 – Catálogos (7.5 pts)
- CRUD de categorías.
- CRUD de clientes.
- CRUD de productos.
- Validaciones.
- Reglas de eliminación.

### Módulo 3 – Ventas (7.5 pts)
- Registro de ventas con varios productos.
- Regla de stock.
- Cálculo de totales.
- Transacción única.

### Módulo 4 – Factura (7.5 pts)
- Generación automática.
- Número correlativo.
- Vista imprimible.

### Preguntas teóricas y técnicas (5 pts)
El profesor realizará preguntas individuales a cada integrante y evaluará sus conocimientos y respuestas.

### Condiciones importantes
- Los módulos 2, 3 y 4 deben funcionar **completos** para recibir su puntuación.
- Si el proyecto no compila o no puede ejecutarse siguiendo este README, el máximo es **17.5 puntos**.

## Objetivos generales

- Cumplir todos los criterios de la rúbrica.
- Lograr que el proyecto compile y se ejecute siguiendo únicamente este README.
- Que cada integrante comprenda y pueda explicar todo el sistema.

## Estructura de la solución (Onion Architecture)

| Proyecto | Capa | Depende de |
|----------|------|------------|
| `src/SistemaPuntoVenta.Domain` | Entidades y contratos de datos | Nada |
| `src/SistemaPuntoVenta.Application` | Casos de uso y servicios | Domain |
| `src/SistemaPuntoVenta.Infrastructure` | EF Core, SQL Server, migraciones y seed | Application, Domain |
| `src/SistemaPuntoVenta.Web` | Interfaz ASP.NET Core MVC | Application, Infrastructure |

### Tiempos de vida (inyección de dependencias)

| Servicio | Tiempo de vida | Motivo |
|----------|----------------|--------|
| `AppDbContext`, `IRepositorio<T>`, `IUnidadDeTrabajo` | Scoped | Una misma unidad de datos por petición web |
| `IResumenSistemaService` | Transient | Sin estado y ligero |
| `IRelojSistema` | Singleton | Sin estado, compartido por toda la aplicación |

## Instalación y ejecución

Requisitos: Visual Studio 2026 (o el SDK de .NET 10) y SQL Server.

1. Clona el repositorio.
2. Revisa la sección de configuración de SQL Server.
3. En Visual Studio abre `SistemaPuntoVenta.slnx`, elige `SistemaPuntoVenta.Web` como proyecto de inicio y presiona **F5**.

Desde la terminal:

```powershell
dotnet run --project src/SistemaPuntoVenta.Web --launch-profile http
```

Luego abre http://localhost:5265. La página de inicio muestra cuántos registros hay en la base de datos.

## Configuración de SQL Server

### A) Con un SQL Server propio (opción por defecto)

`appsettings.json` apunta a `localhost` con autenticación de Windows. Al iniciar, la aplicación crea la base `ColmadoPOS`, aplica las migraciones y carga los datos iniciales. Si tu instancia tiene otro nombre (por ejemplo `localhost\SQLEXPRESS`), cambia `Server` en la cadena de conexión.

### B) Con la base compartida del equipo

1. Instala [Tailscale](https://tailscale.com/download) y acepta la invitación del dueño del servidor.
2. En `src/SistemaPuntoVenta.Web`, copia `appsettings.Local.example.json` como `appsettings.Local.json`.
3. Escribe la clave que te den por privado (la IP del servidor ya viene puesta).

`appsettings.Local.json` está en `.gitignore`: **nunca subas la clave a GitHub**. La PC servidor debe estar encendida y conectada a Tailscale.

En la PC servidor (una sola vez, PowerShell como administrador):

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\configurar-servidor-bd.ps1
```

## Migraciones

```powershell
dotnet tool restore
dotnet ef migrations add NombreDelCambio --project src/SistemaPuntoVenta.Infrastructure --startup-project src/SistemaPuntoVenta.Web
dotnet ef database update --project src/SistemaPuntoVenta.Infrastructure --startup-project src/SistemaPuntoVenta.Web
```

La base compartida es de todos: avisa al equipo antes de aplicarle una migración.

## Contribución de los integrantes

> Se completará durante el desarrollo, indicando qué aportó cada integrante.

| Integrante | Contribución |
|------------|--------------|
| Integrante 1 | _(Rosanny)_ | Módulo 2: CRUD de categorías, CRUD de clientes, CRUD de productos, Validaciones y Reglas de eliminación |
| Integrante 2 (Gadier) | Módulo 1 y 4: arquitectura Onion, inyección de dependencias, EF Core, migraciones, seed y base de datos SQL Server entre otras cosas...|
| Integrante 3 | _(Jeycoll)_ | Modulo 3: Registro de ventas con varios productos, Regla de stock, Cálculo de totales, Transacción única |


## Documentación

La carpeta [`docs/`](docs/) está reservada para la documentación del proyecto (decisiones, diagramas, notas del equipo).
