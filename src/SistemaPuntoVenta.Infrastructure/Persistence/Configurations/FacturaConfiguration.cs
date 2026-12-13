using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPuntoVenta.Domain.Entities;

namespace SistemaPuntoVenta.Infrastructure.Persistence.Configurations;

public class FacturaConfiguration : IEntityTypeConfiguration<Factura>
{
    public void Configure(EntityTypeBuilder<Factura> builder)
    {
        builder.HasIndex(f => f.Numero).IsUnique();

        // Uno a uno: cada venta tiene como máximo una factura.
        builder.HasOne(f => f.Venta)
               .WithOne(v => v.Factura)
               .HasForeignKey<Factura>(f => f.VentaId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
