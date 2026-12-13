using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPuntoVenta.Domain.Entities;

namespace SistemaPuntoVenta.Infrastructure.Persistence.Configurations;

public class DetalleVentaConfiguration : IEntityTypeConfiguration<DetalleVenta>
{
    public void Configure(EntityTypeBuilder<DetalleVenta> builder)
    {
        builder.ToTable("DetallesVenta", t =>
            t.HasCheckConstraint("CK_DetallesVenta_Cantidad", "[Cantidad] > 0"));

        // Cascade: el detalle no existe sin su venta.
        builder.HasOne(d => d.Venta)
               .WithMany(v => v.Detalles)
               .HasForeignKey(d => d.VentaId)
               .OnDelete(DeleteBehavior.Cascade);

        // Restrict: no se puede borrar un producto ya vendido.
        builder.HasOne(d => d.Producto)
               .WithMany(p => p.DetallesVenta)
               .HasForeignKey(d => d.ProductoId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
