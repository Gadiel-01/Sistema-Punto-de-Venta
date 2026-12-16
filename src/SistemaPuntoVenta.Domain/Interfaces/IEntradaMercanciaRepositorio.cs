using SistemaPuntoVenta.Domain.Entities;

namespace SistemaPuntoVenta.Domain.Interfaces;

public interface IEntradaMercanciaRepositorio : IRepositorio<EntradaMercancia>
{
    Task<IReadOnlyList<EntradaMercancia>> ObtenerRecientesAsync(int cantidad, CancellationToken ct = default);
}
