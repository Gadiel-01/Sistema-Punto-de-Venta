using System.Linq.Expressions;
using SistemaPuntoVenta.Domain.Common;

namespace SistemaPuntoVenta.Domain.Interfaces;

/// <summary>
/// Operaciones básicas de datos. El dominio define el contrato e
/// Infrastructure lo implementa con Entity Framework Core.
/// </summary>
public interface IRepositorio<T> where T : EntidadBase
{
    Task<IReadOnlyList<T>> ObtenerTodosAsync(CancellationToken ct = default);
    Task<T?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<bool> ExisteAsync(Expression<Func<T, bool>> condicion, CancellationToken ct = default);
    Task<int> ContarAsync(CancellationToken ct = default);
    void Agregar(T entidad);
    void Actualizar(T entidad);
    void Eliminar(T entidad);
}
