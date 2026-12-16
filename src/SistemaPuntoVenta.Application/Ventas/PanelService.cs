using SistemaPuntoVenta.Application.Abstractions;
using SistemaPuntoVenta.Domain.Interfaces;
using SistemaPuntoVenta.Domain.Reportes;

namespace SistemaPuntoVenta.Application.Ventas;

public record PanelVentas(
    int VentasHoy,
    decimal TotalHoy,
    decimal PorCobrar,
    int ClientesConDeuda,
    int DiasMasVendidos,
    IReadOnlyList<ProductoVendido> MasVendidos);

/// <summary>Cifras del día para la pantalla de inicio. Las ventas anuladas no cuentan.</summary>
public class PanelService(IVentaRepositorio ventas, IRelojSistema reloj)
{
    private const int Dias = 30;

    public async Task<PanelVentas> ObtenerAsync(CancellationToken ct = default)
    {
        var hoy = reloj.Ahora.Date;
        var (cantidad, total) = await ventas.ObtenerTotalesAsync(hoy, hoy.AddDays(1), ct);
        var masVendidos = await ventas.ObtenerMasVendidosAsync(hoy.AddDays(-(Dias - 1)), 5, ct);

        var creditos = (await ventas.ObtenerCreditosAsync(null, ct)).Where(v => v.Pendiente > 0).ToList();

        return new PanelVentas(
            cantidad, total,
            creditos.Sum(v => v.Pendiente),
            creditos.Select(v => v.ClienteId).Distinct().Count(),
            Dias, masVendidos);
    }
}
