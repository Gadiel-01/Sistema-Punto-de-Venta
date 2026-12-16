using Microsoft.EntityFrameworkCore;
using SistemaPuntoVenta.Domain.Entities;

namespace SistemaPuntoVenta.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<DetalleVenta> DetallesVenta => Set<DetalleVenta>();
    public DbSet<Factura> Facturas => Set<Factura>();
    public DbSet<SecuenciaFactura> SecuenciasFactura => Set<SecuenciaFactura>();
    public DbSet<Negocio> Negocio => Set<Negocio>();
    public DbSet<Abono> Abonos => Set<Abono>();
    public DbSet<EntradaMercancia> EntradasMercancia => Set<EntradaMercancia>();

    // Aplica todas las clases de la carpeta Configurations.
    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

    // Todos los decimales (dinero y cantidades) usan 2 posiciones.
    protected override void ConfigureConventions(ModelConfigurationBuilder builder) =>
        builder.Properties<decimal>().HavePrecision(18, 2);
}
