namespace SistemaPuntoVenta.Application.Sistema;

public interface IResumenSistemaService
{
    Task<ResumenSistema> ObtenerAsync(CancellationToken ct = default);
}
