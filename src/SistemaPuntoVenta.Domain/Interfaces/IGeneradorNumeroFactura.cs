namespace SistemaPuntoVenta.Domain.Interfaces;

public interface IGeneradorNumeroFactura
{
    /// <summary>
    /// Entrega el siguiente número correlativo. Debe llamarse dentro de la transacción de la venta:
    /// si la venta se cancela, el número también se devuelve y no quedan huecos.
    /// </summary>
    Task<int> SiguienteAsync(CancellationToken ct = default);
}
