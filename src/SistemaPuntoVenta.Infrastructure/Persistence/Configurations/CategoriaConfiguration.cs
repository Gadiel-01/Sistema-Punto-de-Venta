using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPuntoVenta.Domain.Entities;

namespace SistemaPuntoVenta.Infrastructure.Persistence.Configurations;

public class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        builder.Property(c => c.Nombre).HasMaxLength(60).IsRequired();
        builder.Property(c => c.Descripcion).HasMaxLength(200);
        builder.HasIndex(c => c.Nombre).IsUnique();

        builder.HasData(DatosIniciales.Categorias);
    }
}
