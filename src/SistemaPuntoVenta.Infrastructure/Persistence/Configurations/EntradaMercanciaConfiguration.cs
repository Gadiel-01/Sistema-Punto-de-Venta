using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPuntoVenta.Domain.Entities;

namespace SistemaPuntoVenta.Infrastructure.Persistence.Configurations;

public class EntradaMercanciaConfiguration : IEntityTypeConfiguration<EntradaMercancia>
{
    public void Configure(EntityTypeBuilder<EntradaMercancia> builder)
    {
        builder.ToTable("EntradasMercancia", t => t.HasCheckConstraint("CK_EntradasMercancia_Cantidad", "[Cantidad] > 0"));
        builder.Property(e => e.Nota).HasMaxLength(200);
        builder.HasIndex(e => e.Fecha);

        // Restrict: un producto con entradas registradas no se puede borrar.
        builder.HasOne(e => e.Producto)
               .WithMany()
               .HasForeignKey(e => e.ProductoId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
