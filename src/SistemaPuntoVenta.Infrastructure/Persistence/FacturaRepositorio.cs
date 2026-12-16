using Microsoft.EntityFrameworkCore;
using SistemaPuntoVenta.Domain.Entities;
using SistemaPuntoVenta.Domain.Interfaces;

namespace SistemaPuntoVenta.Infrastructure.Persistence;

public class FacturaRepositorio(AppDbContext context) : Repositorio<Factura>(context), IFacturaRepositorio
{
    private readonly AppDbContext _context = context;

    // Solo sirve para saber si la venta ya tiene factura.
    public Task<Factura?> ObtenerPorVentaAsync(int ventaId, CancellationToken ct = default) =>
        _context.Facturas.AsNoTracking().FirstOrDefaultAsync(f => f.VentaId == ventaId, ct);

    public async Task<IReadOnlyList<Factura>> ObtenerListadoAsync(CancellationToken ct = default) =>
        await _context.Facturas.AsNoTracking()
            .Include(f => f.Venta).ThenInclude(v => v!.Cliente)
            .OrderByDescending(f => f.Numero)
            .ToListAsync(ct);

    public Task<Factura?> ObtenerCompletaAsync(int id, CancellationToken ct = default) =>
        _context.Facturas.AsNoTracking()
            .Include(f => f.Venta).ThenInclude(v => v!.Cliente)
            .Include(f => f.Venta).ThenInclude(v => v!.Detalles).ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(f => f.Id == id, ct);
}
