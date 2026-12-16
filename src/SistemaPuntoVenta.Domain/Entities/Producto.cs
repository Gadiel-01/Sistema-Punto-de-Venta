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

    /// <summary>Entrada de mercancía: suma lo que llegó al almacén.</summary>
    public void AgregarStock(decimal cantidad)
    {
        if (cantidad <= 0)
            throw new ReglaNegocioException($"La cantidad de {Nombre} debe ser mayor que cero.");

        Stock += cantidad;
    }

    /// <summary>Regla de stock: nunca se vende más de lo que hay.</summary>
    public void DescontarStock(decimal cantidad)
    {
        if (cantidad <= 0)
            throw new ReglaNegocioException($"La cantidad de {Nombre} debe ser mayor que cero.");

        if (cantidad > Stock)
            throw new ReglaNegocioException(
                $"No hay suficiente {Nombre}: pediste {cantidad:0.##} y quedan {Stock:0.##} ({UnidadMedida}).");

        Stock -= cantidad;
    }
}
