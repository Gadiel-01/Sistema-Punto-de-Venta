using SistemaPuntoVenta.Domain.Entities;
using SistemaPuntoVenta.Domain.Reportes;

namespace SistemaPuntoVenta.Domain.Interfaces;

/// <summary>Consultas de ventas que necesitan traer también cliente y productos.</summary>
public interface IVentaRepositorio : IRepositorio<Venta>
{
    Task<IReadOnlyList<Venta>> ObtenerHistorialAsync(CancellationToken ct = default);
    Task<Venta?> ObtenerConDetallesAsync(int id, CancellationToken ct = default);

    /// <summary>Venta con sus productos y abonos, lista para modificarse (por ejemplo, anularla).</summary>
    Task<Venta?> ObtenerParaAnularAsync(int id, CancellationToken ct = default);

    /// <summary>Ventas fiadas no anuladas, con cliente y abonos. Si se indica el cliente, solo las suyas.</summary>
    Task<IReadOnlyList<Venta>> ObtenerCreditosAsync(int? clienteId, CancellationToken ct = default);

    /// <summary>Cantidad de ventas y monto vendido entre dos fechas (sin contar las anuladas).</summary>
    Task<(int Cantidad, decimal Total)> ObtenerTotalesAsync(DateTime desde, DateTime hasta, CancellationToken ct = default);

    Task<IReadOnlyList<ProductoVendido>> ObtenerMasVendidosAsync(DateTime desde, int cantidad, CancellationToken ct = default);
}
