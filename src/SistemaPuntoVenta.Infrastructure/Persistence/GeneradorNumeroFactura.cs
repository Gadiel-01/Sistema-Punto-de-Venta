using Microsoft.EntityFrameworkCore;
using SistemaPuntoVenta.Domain.Interfaces;

namespace SistemaPuntoVenta.Infrastructure.Persistence;

public class GeneradorNumeroFactura(AppDbContext context) : IGeneradorNumeroFactura
{
    public async Task<int> SiguienteAsync(CancellationToken ct = default)
    {
        var secuencia = context.SecuenciasFactura.Where(s => s.Id == 1);

        // El UPDATE bloquea la fila hasta que termine la transacción: si dos ventas piden
        // número a la vez, la segunda espera y recibe el siguiente. Nunca se repite.
        await secuencia.ExecuteUpdateAsync(s => s.SetProperty(x => x.UltimoNumero, x => x.UltimoNumero + 1), ct);

        return await secuencia.AsNoTracking().Select(s => s.UltimoNumero).SingleAsync(ct);
    }
}
