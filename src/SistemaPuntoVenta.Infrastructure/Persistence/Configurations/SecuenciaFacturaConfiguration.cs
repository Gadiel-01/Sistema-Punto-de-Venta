using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPuntoVenta.Domain.Entities;

namespace SistemaPuntoVenta.Infrastructure.Persistence.Configurations;

public class SecuenciaFacturaConfiguration : IEntityTypeConfiguration<SecuenciaFactura>
{
    public void Configure(EntityTypeBuilder<SecuenciaFactura> builder)
    {
        builder.ToTable("SecuenciasFactura");

        // Seed: la secuencia empieza en 0, así que la primera factura es la número 1.
        builder.HasData(new SecuenciaFactura { Id = 1, UltimoNumero = 0 });
    }
}
