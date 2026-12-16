using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPuntoVenta.Domain.Entities;

namespace SistemaPuntoVenta.Infrastructure.Persistence.Configurations;

public class NegocioConfiguration : IEntityTypeConfiguration<Negocio>
{
    public void Configure(EntityTypeBuilder<Negocio> builder)
    {
        builder.ToTable("Negocio");
        // Siempre es la fila 1: el Id no lo genera SQL Server.
        builder.Property(n => n.Id).ValueGeneratedNever();
        builder.Property(n => n.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(n => n.Direccion).HasMaxLength(200);
        builder.Property(n => n.Telefono).HasMaxLength(20);
        builder.Property(n => n.Rnc).HasMaxLength(11);

        // Seed: la única fila con el nombre del colmado; el resto se llena desde la pantalla.
        builder.HasData(new Negocio { Id = Negocio.IdUnico, Nombre = "Colmado JRG" });
    }
}
