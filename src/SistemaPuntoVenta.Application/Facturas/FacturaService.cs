using SistemaPuntoVenta.Application.Abstractions;
using SistemaPuntoVenta.Domain.Common;
using SistemaPuntoVenta.Domain.Entities;
using SistemaPuntoVenta.Domain.Interfaces;

namespace SistemaPuntoVenta.Application.Facturas;

public class FacturaService(
    IFacturaRepositorio facturas,
    IRepositorio<Venta> ventas,
    IGeneradorNumeroFactura generador,
    IUnidadDeTrabajo unidadDeTrabajo,
    IRelojSistema reloj)
{
    public Task<IReadOnlyList<Factura>> ObtenerListadoAsync(CancellationToken ct = default) =>
        facturas.ObtenerListadoAsync(ct);

    public Task<Factura?> ObtenerAsync(int id, CancellationToken ct = default) =>
        facturas.ObtenerCompletaAsync(id, ct);

    /// <summary>
    /// Para ventas hechas antes de que existieran las facturas. Si la venta ya tiene factura
    /// devuelve esa misma, así que presionar dos veces no crea una segunda.
    /// </summary>
    public async Task<int> GenerarParaVentaAsync(int ventaId, CancellationToken ct = default)
    {
        var facturaId = 0;

        await unidadDeTrabajo.EjecutarEnTransaccionAsync(async () =>
        {
            if (!await ventas.ExisteAsync(v => v.Id == ventaId, ct))
                throw new ReglaNegocioException("La venta no existe.");

            var existente = await facturas.ObtenerPorVentaAsync(ventaId, ct);
            if (existente is not null)
            {
                facturaId = existente.Id;
                return;
            }

            var factura = new Factura
            {
                VentaId = ventaId,
                Numero = await generador.SiguienteAsync(ct),
                FechaEmision = reloj.Ahora
            };
            facturas.Agregar(factura);
            await unidadDeTrabajo.GuardarCambiosAsync(ct);
            facturaId = factura.Id;
        }, ct);

        return facturaId;
    }
}
