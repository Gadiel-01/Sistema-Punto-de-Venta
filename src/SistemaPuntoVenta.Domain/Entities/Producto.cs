using SistemaPuntoVenta.Domain.Common;

namespace SistemaPuntoVenta.Domain.Entities;

public class Producto : EntidadBase
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;

    /// <summary>Cómo se vende en el colmado: Unidad, Libra, Botella, etc.</summary>
    public string UnidadMedida { get; set; } = "Unidad";

    public decimal PrecioVenta { get; set; }

    /// <summary>Es decimal porque se puede vender media libra.</summary>
    public decimal Stock { get; set; }

    public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }

    public ICollection<DetalleVenta> DetallesVenta { get; set; } = new List<DetalleVenta>();
}
