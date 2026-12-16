using SistemaPuntoVenta.Domain.Common;

namespace SistemaPuntoVenta.Domain.Entities;

public class Factura : EntidadBase
{
    /// <summary>Número correlativo; no se puede repetir.</summary>
    public int Numero { get; set; }
    public DateTime FechaEmision { get; set; }

    public int VentaId { get; set; }
    public Venta? Venta { get; set; }

    /// <summary>Cómo se imprime el número: FAC-000001.</summary>
    public string NumeroFormateado => $"FAC-{Numero:D6}";
}
