using SistemaPuntoVenta.Domain.Entities;

namespace SistemaPuntoVenta.Domain.Interfaces;

/// <summary>Consultas de ventas que necesitan traer también cliente y productos.</summary>
public interface IVentaRepositorio : IRepositorio<Venta>
{
    Task<IReadOnlyList<Venta>> ObtenerHistorialAsync(CancellationToken ct = default);
    Task<Venta?> ObtenerConDetallesAsync(int id, CancellationToken ct = default);
}
