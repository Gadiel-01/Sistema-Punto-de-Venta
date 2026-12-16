namespace SistemaPuntoVenta.Application.Ventas;

/// <summary>Cómo se paga la venta: fiado, o de contado con el monto que entregó el cliente (opcional).</summary>
public record PagoVenta(bool EsCredito = false, decimal? MontoRecibido = null);
