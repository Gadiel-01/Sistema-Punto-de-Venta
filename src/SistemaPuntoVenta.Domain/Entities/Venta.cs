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

    /// <summary>Venta fiada: el cliente paga después con abonos.</summary>
    public bool EsCredito { get; set; }

    /// <summary>Lo que entregó el cliente (solo ventas de contado y si se escribió).</summary>
    public decimal? MontoRecibido { get; set; }

    public bool Anulada { get; set; }
    public DateTime? FechaAnulacion { get; set; }
    public string? MotivoAnulacion { get; set; }

    public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
    public ICollection<Abono> Abonos { get; set; } = new List<Abono>();
    public Factura? Factura { get; set; }

    public decimal Abonado => Abonos.Sum(a => a.Monto);

    /// <summary>Lo que el cliente todavía debe de esta venta (0 si es de contado o está anulada).</summary>
    public decimal Pendiente => EsCredito && !Anulada ? Total - Abonado : 0m;

    /// <summary>La devuelta: lo recibido menos el total.</summary>
    public decimal? Devuelta => MontoRecibido is null ? null : MontoRecibido - Total;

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

    /// <summary>Define cómo se paga: fiado (a un cliente registrado) o de contado, con el monto recibido si se escribió.</summary>
    public void DefinirPago(Cliente cliente, bool esCredito, decimal? montoRecibido)
    {
        if (esCredito)
        {
            if (cliente.EsDeContado)
                throw new ReglaNegocioException("Para vender fiado elige un cliente registrado, no el cliente de contado.");

            EsCredito = true;
            MontoRecibido = null;
            return;
        }

        if (montoRecibido is null)
            return;

        if (montoRecibido < 0 || decimal.Round(montoRecibido.Value, 2) != montoRecibido)
            throw new ReglaNegocioException("El monto recibido debe ser un valor válido con 2 decimales como máximo.");

        if (montoRecibido < Total)
            throw new ReglaNegocioException(
                $"El monto recibido (RD$ {montoRecibido:N2}) no alcanza para pagar el total (RD$ {Total:N2}).");

        MontoRecibido = montoRecibido;
    }

    /// <summary>Anula la venta y devuelve los productos al inventario. No se borra: queda el registro.</summary>
    public void Anular(string? motivo, DateTime fecha)
    {
        if (Anulada)
            throw new ReglaNegocioException("La venta ya está anulada.");

        if (string.IsNullOrWhiteSpace(motivo))
            throw new ReglaNegocioException("Escribe el motivo de la anulación.");

        if (Abonos.Count > 0)
            throw new ReglaNegocioException("No se puede anular una venta que ya tiene abonos registrados.");

        foreach (var detalle in Detalles)
        {
            var producto = detalle.Producto
                ?? throw new ReglaNegocioException("No se pudo devolver el inventario de la venta.");
            producto.AgregarStock(detalle.Cantidad);
        }

        Anulada = true;
        FechaAnulacion = fecha;
        MotivoAnulacion = motivo.Trim();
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
