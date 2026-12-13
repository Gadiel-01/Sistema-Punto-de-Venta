using SistemaPuntoVenta.Domain.Interfaces;

namespace SistemaPuntoVenta.Infrastructure.Persistence;

public class UnidadDeTrabajo(AppDbContext context) : IUnidadDeTrabajo
{
    public Task<int> GuardarCambiosAsync(CancellationToken ct = default) =>
        context.SaveChangesAsync(ct);
}
