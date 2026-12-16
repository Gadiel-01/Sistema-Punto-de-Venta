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

    /// <summary>Agrega un renglón con el precio actual del producto y descuenta su stock.</summary>
    public void AgregarDetalle(Producto producto, decimal cantidad)
    {
        producto.DescontarStock(cantidad);

        Detalles.Add(new DetalleVenta
        {
            ProductoId = producto.Id,
            Producto = producto,
            Cantidad = cantidad,
            PrecioUnitario = producto.PrecioVenta,
            Importe = Redondear(cantidad * producto.PrecioVenta)
        });
    }

    /// <summary>Una venta tiene como máximo una factura.</summary>
    public void EmitirFactura(int numero, DateTime fechaEmision)
    {
        if (Factura is not null)
            throw new ReglaNegocioException("La venta ya tiene factura.");

        Factura = new Factura { Numero = numero, FechaEmision = fechaEmision };
    }

    /// <summary>Subtotal = suma de importes; ITBIS = subtotal x tasa; Total = subtotal + ITBIS.</summary>
    public void CalcularTotales(decimal tasaItbis)
    {
        Subtotal = Detalles.Sum(d => d.Importe);
        Itbis = Redondear(Subtotal * tasaItbis);
        Total = Subtotal + Itbis;
    }

    private static decimal Redondear(decimal valor) => Math.Round(valor, 2, MidpointRounding.AwayFromZero);
}
