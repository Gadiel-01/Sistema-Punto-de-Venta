using SistemaPuntoVenta.Domain.Common;

namespace SistemaPuntoVenta.Domain.Entities;

/// <summary>Un pago que hace el cliente para saldar una venta fiada.</summary>
public class Abono : EntidadBase
{
    public int VentaId { get; set; }
    public Venta? Venta { get; set; }

    public DateTime Fecha { get; set; }
    public decimal Monto { get; set; }
    public string? Nota { get; set; }
}
