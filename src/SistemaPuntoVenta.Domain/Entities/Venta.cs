using SistemaPuntoVenta.Domain.Common;

namespace SistemaPuntoVenta.Domain.Entities;

/// <summary>Encabezado de una venta. Los productos vendidos están en <see cref="Detalles"/>.</summary>
public class Venta : EntidadBase
{
    public DateTime Fecha { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Itbis { get; set; }
    public decimal Total { get; set; }

    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
    public Factura? Factura { get; set; }
}
