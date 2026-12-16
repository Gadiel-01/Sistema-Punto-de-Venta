using SistemaPuntoVenta.Application.Abstractions;
using SistemaPuntoVenta.Domain.Common;
using SistemaPuntoVenta.Domain.Entities;
using SistemaPuntoVenta.Domain.Interfaces;

namespace SistemaPuntoVenta.Application.Ventas;

public class VentaService(
    IVentaRepositorio ventas,
    IRepositorio<Producto> productos,
    IRepositorio<Cliente> clientes,
    IUnidadDeTrabajo unidadDeTrabajo,
    IGeneradorNumeroFactura generadorFactura,
    IRelojSistema reloj,
    OpcionesVenta opciones)
{
    public decimal TasaItbis => opciones.TasaItbis;

    public Task<IReadOnlyList<Venta>> ObtenerHistorialAsync(CancellationToken ct = default) =>
        ventas.ObtenerHistorialAsync(ct);

    public Task<Venta?> ObtenerAsync(int id, CancellationToken ct = default) =>
        ventas.ObtenerConDetallesAsync(id, ct);

    /// <summary>Registra una venta con varios productos y genera su factura.</summary>
    public async Task<VentaRegistrada> RegistrarAsync(
        int clienteId, IReadOnlyCollection<LineaVenta> lineas, PagoVenta? pago = null, CancellationToken ct = default)
    {
        pago ??= new PagoVenta();

        if (lineas.Count == 0)
            throw new ReglaNegocioException("Agrega al menos un producto a la venta.");

        if (lineas.Any(l => l.ProductoId <= 0))
            throw new ReglaNegocioException("Hay un renglón sin producto.");

        if (lineas.Any(l => l.Cantidad <= 0 || decimal.Round(l.Cantidad, 2) != l.Cantidad))
            throw new ReglaNegocioException("Las cantidades deben ser mayores que cero y con 2 decimales como máximo.");

        // Si el mismo producto aparece dos veces, se suma antes de revisar el stock.
        var agrupadas = lineas
            .GroupBy(l => l.ProductoId)
            .Select(g => new LineaVenta(g.Key, g.Sum(l => l.Cantidad)))
            .OrderBy(l => l.ProductoId)
            .ToList();

        Venta venta = null!;

        await unidadDeTrabajo.EjecutarEnTransaccionAsync(async () =>
        {
            // Se crea aquí dentro para que un reintento empiece desde cero.
            venta = new Venta { ClienteId = clienteId, Fecha = reloj.Ahora };

            var cliente = await clientes.ObtenerPorIdAsync(clienteId, ct)
                ?? throw new ReglaNegocioException("Selecciona un cliente válido.");

            foreach (var linea in agrupadas)
            {
                var producto = await productos.ObtenerPorIdAsync(linea.ProductoId, ct)
                    ?? throw new ReglaNegocioException("Uno de los productos ya no existe.");

                venta.AgregarDetalle(producto, linea.Cantidad);
            }

            venta.CalcularTotales(opciones.TasaItbis);
            venta.DefinirPago(cliente, pago.EsCredito, pago.MontoRecibido);

            // La factura nace con la venta, dentro de la misma transacción.
            venta.EmitirFactura(await generadorFactura.SiguienteAsync(ct), venta.Fecha);
            ventas.Agregar(venta);

            // Un solo guardado: venta, detalles, stock y factura van juntos.
            await unidadDeTrabajo.GuardarCambiosAsync(ct);
        }, ct);

        return new VentaRegistrada(venta.Id, venta.Factura!.Id, venta.Factura.NumeroFormateado);
    }

    /// <summary>Anula la venta (y su factura) y devuelve los productos al inventario.</summary>
    public async Task AnularAsync(int ventaId, string? motivo, CancellationToken ct = default)
    {
        await unidadDeTrabajo.EjecutarEnTransaccionAsync(async () =>
        {
            var venta = await ventas.ObtenerParaAnularAsync(ventaId, ct)
                ?? throw new ReglaNegocioException("La venta no existe.");

            venta.Anular(motivo, reloj.Ahora);
            await unidadDeTrabajo.GuardarCambiosAsync(ct);
        }, ct);
    }
}
