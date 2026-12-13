using SistemaPuntoVenta.Domain.Common;

namespace SistemaPuntoVenta.Domain.Entities;

public class Categoria : EntidadBase
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }

    // Una categoría tiene muchos productos.
    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
