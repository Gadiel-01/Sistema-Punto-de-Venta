using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SistemaPuntoVenta.Domain.Common;
using SistemaPuntoVenta.Domain.Interfaces;

namespace SistemaPuntoVenta.Infrastructure.Persistence;

public class Repositorio<T>(AppDbContext context) : IRepositorio<T> where T : EntidadBase
{
    private readonly DbSet<T> _set = context.Set<T>();

    public async Task<IReadOnlyList<T>> ObtenerTodosAsync(CancellationToken ct = default) =>
        await _set.AsNoTracking().ToListAsync(ct);

    public async Task<T?> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        await _set.FindAsync([id], ct);

    public Task<bool> ExisteAsync(Expression<Func<T, bool>> condicion, CancellationToken ct = default) =>
        _set.AnyAsync(condicion, ct);

    public Task<int> ContarAsync(CancellationToken ct = default) => _set.CountAsync(ct);

    public void Agregar(T entidad) => _set.Add(entidad);
    public void Actualizar(T entidad) => _set.Update(entidad);
    public void Eliminar(T entidad) => _set.Remove(entidad);
}
