using SistemaPuntoVenta.Domain.Common;

namespace SistemaPuntoVenta.Domain.Entities;

/// <summary>Un renglón de la venta: qué producto, cuánto y a qué precio.</summary>
public class DetalleVenta : EntidadBase
{
    public int VentaId { get; set; }
    public Venta? Venta { get; set; }

    public int ProductoId { get; set; }
    public Producto? Producto { get; set; }

    public decimal Cantidad { get; set; }

    /// <summary>Precio al momento de vender (el del producto puede cambiar después).</summary>
    public decimal PrecioUnitario { get; set; }

    public decimal Importe { get; set; }
}
