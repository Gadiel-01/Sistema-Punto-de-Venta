using SistemaPuntoVenta.Domain.Common;

namespace SistemaPuntoVenta.Domain.Entities;

/// <summary>Mercancía que llega al colmado (un pedido del suplidor). Suma al inventario del producto.</summary>
public class EntradaMercancia : EntidadBase
{
    public DateTime Fecha { get; set; }

    public int ProductoId { get; set; }
    public Producto? Producto { get; set; }

    public decimal Cantidad { get; set; }
    public string? Nota { get; set; }
}
