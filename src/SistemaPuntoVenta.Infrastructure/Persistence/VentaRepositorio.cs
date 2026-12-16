using Microsoft.EntityFrameworkCore;
using SistemaPuntoVenta.Domain.Entities;
using SistemaPuntoVenta.Domain.Interfaces;

namespace SistemaPuntoVenta.Infrastructure.Persistence;

public class VentaRepositorio(AppDbContext context) : Repositorio<Venta>(context), IVentaRepositorio
{
    private readonly AppDbContext _context = context;

    public async Task<IReadOnlyList<Venta>> ObtenerHistorialAsync(CancellationToken ct = default) =>
        await _context.Ventas.AsNoTracking()
            .Include(v => v.Cliente)
            .Include(v => v.Factura)
            .OrderByDescending(v => v.Fecha)
            .ToListAsync(ct);

    public Task<Venta?> ObtenerConDetallesAsync(int id, CancellationToken ct = default) =>
        _context.Ventas.AsNoTracking()
            .Include(v => v.Cliente)
            .Include(v => v.Factura)
            .Include(v => v.Detalles).ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(v => v.Id == id, ct);
}
