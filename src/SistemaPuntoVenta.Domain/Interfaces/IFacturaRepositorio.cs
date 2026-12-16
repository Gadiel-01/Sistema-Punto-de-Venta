using SistemaPuntoVenta.Domain.Entities;

namespace SistemaPuntoVenta.Domain.Interfaces;

public interface IFacturaRepositorio : IRepositorio<Factura>
{
    Task<Factura?> ObtenerPorVentaAsync(int ventaId, CancellationToken ct = default);
    Task<IReadOnlyList<Factura>> ObtenerListadoAsync(CancellationToken ct = default);

    /// <summary>Factura con cliente, productos y totales, lista para imprimir.</summary>
    Task<Factura?> ObtenerCompletaAsync(int id, CancellationToken ct = default);
}
