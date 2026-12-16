using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPuntoVenta.Domain.Entities;

namespace SistemaPuntoVenta.Infrastructure.Persistence.Configurations;

public class AbonoConfiguration : IEntityTypeConfiguration<Abono>
{
    public void Configure(EntityTypeBuilder<Abono> builder)
    {
        builder.ToTable("Abonos", t => t.HasCheckConstraint("CK_Abonos_Monto", "[Monto] > 0"));
        builder.Property(a => a.Nota).HasMaxLength(200);

        // Restrict: una venta con abonos no se puede borrar.
        builder.HasOne(a => a.Venta)
               .WithMany(v => v.Abonos)
               .HasForeignKey(a => a.VentaId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
