using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SistemaPuntoVenta.Domain.Common;
using SistemaPuntoVenta.Domain.Interfaces;

namespace SistemaPuntoVenta.Infrastructure.Persistence;

public class UnidadDeTrabajo(AppDbContext context) : IUnidadDeTrabajo
{
    private const int ErrorInterbloqueo = 1205;
    private const int MaximoIntentos = 6;

    public Task<int> GuardarCambiosAsync(CancellationToken ct = default) =>
        context.SaveChangesAsync(ct);

    public async Task EjecutarEnTransaccionAsync(Func<Task> operacion, CancellationToken ct = default)
    {
        for (var intento = 1; ; intento++)
        {
            try
            {
                // Serializable: nadie puede cambiar las filas leídas hasta que la venta termine,
                // así dos cajas no venden la misma última unidad.
                await using var transaccion =
                    await context.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);

                await operacion();
                await transaccion.CommitAsync(ct);
                return;
            }
            catch (Exception ex)
            {
                // Al salir sin Commit la transacción se revierte sola; se descartan los cambios en memoria.
                context.ChangeTracker.Clear();

                if (!EsInterbloqueo(ex))
                    throw;

                // SQL Server canceló esta transacción porque otra venta usaba los mismos productos:
                // se espera un momento y se repite completa.
                if (intento == MaximoIntentos)
                    throw new ReglaNegocioException(
                        "Otra venta estaba usando los mismos productos. Vuelve a presionar Registrar.");

                await Task.Delay(Random.Shared.Next(50, 150) * intento, ct);
            }
        }
    }

    private static bool EsInterbloqueo(Exception? ex)
    {
        for (; ex is not null; ex = ex.InnerException)
            if (ex is SqlException { Number: ErrorInterbloqueo })
                return true;
        return false;
    }
}
