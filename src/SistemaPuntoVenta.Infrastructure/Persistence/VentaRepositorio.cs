using Microsoft.EntityFrameworkCore;
using SistemaPuntoVenta.Domain.Entities;
using SistemaPuntoVenta.Domain.Interfaces;
using SistemaPuntoVenta.Domain.Reportes;

namespace SistemaPuntoVenta.Infrastructure.Persistence;

public class VentaRepositorio(AppDbContext context) : Repositorio<Venta>(context), IVentaRepositorio
{
    private readonly AppDbContext _context = context;

    public async Task<IReadOnlyList<Venta>> ObtenerHistorialAsync(CancellationToken ct = default) =>
        await _context.Ventas.AsNoTracking()
            .Include(v => v.Cliente)
            .Include(v => v.Factura)
            .Include(v => v.Abonos)
            .OrderByDescending(v => v.Fecha)
            .ToListAsync(ct);

    public Task<Venta?> ObtenerConDetallesAsync(int id, CancellationToken ct = default) =>
        _context.Ventas.AsNoTracking()
            .Include(v => v.Cliente)
            .Include(v => v.Factura)
            .Include(v => v.Abonos)
            .Include(v => v.Detalles).ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(v => v.Id == id, ct);

    public Task<Venta?> ObtenerParaAnularAsync(int id, CancellationToken ct = default) =>
        _context.Ventas
            .Include(v => v.Abonos)
            .Include(v => v.Detalles).ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(v => v.Id == id, ct);

    public async Task<IReadOnlyList<Venta>> ObtenerCreditosAsync(int? clienteId, CancellationToken ct = default) =>
        await _context.Ventas.AsNoTracking()
            .Include(v => v.Cliente)
            .Include(v => v.Factura)
            .Include(v => v.Abonos)
            .Where(v => v.EsCredito && !v.Anulada && (clienteId == null || v.ClienteId == clienteId))
            .OrderBy(v => v.Fecha).ThenBy(v => v.Id)
            .ToListAsync(ct);

    public async Task<(int Cantidad, decimal Total)> ObtenerTotalesAsync(DateTime desde, DateTime hasta, CancellationToken ct = default)
    {
        var consulta = _context.Ventas.AsNoTracking().Where(v => !v.Anulada && v.Fecha >= desde && v.Fecha < hasta);
        var cantidad = await consulta.CountAsync(ct);
        var total = await consulta.SumAsync(v => (decimal?)v.Total, ct) ?? 0m;
        return (cantidad, total);
    }

    public async Task<IReadOnlyList<ProductoVendido>> ObtenerMasVendidosAsync(DateTime desde, int cantidad, CancellationToken ct = default)
    {
        var filas = await _context.DetallesVenta.AsNoTracking()
            .Where(d => !d.Venta!.Anulada && d.Venta.Fecha >= desde)
            .GroupBy(d => new { d.ProductoId, d.Producto!.Nombre, d.Producto.UnidadMedida })
            .Select(g => new { g.Key.Nombre, g.Key.UnidadMedida, Cantidad = g.Sum(x => x.Cantidad), Total = g.Sum(x => x.Importe) })
            .OrderByDescending(x => x.Total)
            .Take(cantidad)
            .ToListAsync(ct);

        return filas.Select(f => new ProductoVendido(f.Nombre, f.UnidadMedida, f.Cantidad, f.Total)).ToList();
    }
}
