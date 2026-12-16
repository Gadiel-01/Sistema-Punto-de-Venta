using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPuntoVenta.Domain.Entities;

namespace SistemaPuntoVenta.Infrastructure.Persistence.Configurations;

public class VentaConfiguration : IEntityTypeConfiguration<Venta>
{
    public void Configure(EntityTypeBuilder<Venta> builder)
    {
        builder.HasIndex(v => v.Fecha);
        builder.Property(v => v.MotivoAnulacion).HasMaxLength(200);

        // Restrict: no se puede borrar un cliente con ventas.
        builder.HasOne(v => v.Cliente)
               .WithMany(c => c.Ventas)
               .HasForeignKey(v => v.ClienteId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
