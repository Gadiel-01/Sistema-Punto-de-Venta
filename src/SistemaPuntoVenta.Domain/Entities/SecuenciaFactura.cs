using SistemaPuntoVenta.Domain.Common;

namespace SistemaPuntoVenta.Domain.Entities;

/// <summary>Contador del número de factura. Hay una sola fila (Id = 1) con el último número usado.</summary>
public class SecuenciaFactura : EntidadBase
{
    public int UltimoNumero { get; set; }
}
