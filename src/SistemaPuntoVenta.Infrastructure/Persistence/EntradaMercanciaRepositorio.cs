using Microsoft.EntityFrameworkCore;
using SistemaPuntoVenta.Domain.Entities;
using SistemaPuntoVenta.Domain.Interfaces;

namespace SistemaPuntoVenta.Infrastructure.Persistence;

public class EntradaMercanciaRepositorio(AppDbContext context) : Repositorio<EntradaMercancia>(context), IEntradaMercanciaRepositorio
{
    public async Task<IReadOnlyList<EntradaMercancia>> ObtenerRecientesAsync(int cantidad, CancellationToken ct = default) =>
        await context.EntradasMercancia.AsNoTracking()
            .Include(e => e.Producto)
            .OrderByDescending(e => e.Fecha).ThenByDescending(e => e.Id)
            .Take(cantidad)
            .ToListAsync(ct);
}
