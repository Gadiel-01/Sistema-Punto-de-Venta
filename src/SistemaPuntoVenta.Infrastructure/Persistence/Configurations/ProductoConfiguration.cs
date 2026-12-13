using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPuntoVenta.Domain.Entities;

namespace SistemaPuntoVenta.Infrastructure.Persistence.Configurations;

public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.Property(p => p.Codigo).HasMaxLength(20).IsRequired();
        builder.Property(p => p.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(p => p.UnidadMedida).HasMaxLength(20).IsRequired();
        builder.HasIndex(p => p.Codigo).IsUnique();

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Productos_Precio", "[PrecioVenta] >= 0");
            t.HasCheckConstraint("CK_Productos_Stock", "[Stock] >= 0");
        });

        // Restrict: no se puede borrar una categoría que tenga productos.
        builder.HasOne(p => p.Categoria)
               .WithMany(c => c.Productos)
               .HasForeignKey(p => p.CategoriaId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(DatosIniciales.Productos);
    }
}
