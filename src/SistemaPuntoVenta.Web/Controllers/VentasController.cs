using Microsoft.AspNetCore.Mvc;
using SistemaPuntoVenta.Application.System;
using SistemaPuntoVenta.Application.Ventas;
using SistemaPuntoVenta.Domain.Common;
using SistemaPuntoVenta.Web.Models;

namespace SistemaPuntoVenta.Web.Controllers;

public class VentasController(
    VentaService ventaService,
    ProductoService productoService,
    ClienteService clienteService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(await ventaService.ObtenerHistorialAsync(ct));

    public async Task<IActionResult> Detalle(int id, CancellationToken ct)
    {
        var venta = await ventaService.ObtenerAsync(id, ct);
        return venta is null ? NotFound() : View(venta);
    }

    public async Task<IActionResult> Nueva(CancellationToken ct) =>
        await MostrarFormulario(new NuevaVentaViewModel(), ct);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Nueva(NuevaVentaViewModel modelo, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            ModelState.AddModelError(string.Empty, "Revisa las cantidades: deben ser números.");
            return await MostrarFormulario(modelo, ct);
        }

        // Se ignoran los renglones que quedaron totalmente vacíos.
        var lineas = modelo.Renglones
            .Where(r => r.ProductoId is not null || r.Cantidad is not null)
            .Select(r => new LineaVenta(r.ProductoId ?? 0, r.Cantidad ?? 0))
            .ToList();

        try
        {
            var pago = new PagoVenta(modelo.EsCredito, modelo.MontoRecibido);
            var registrada = await ventaService.RegistrarAsync(modelo.ClienteId, lineas, pago, ct);
            TempData["Mensaje"] = modelo.EsCredito
                ? $"Venta fiada registrada. Factura {registrada.NumeroFactura}."
                : $"Venta registrada. Factura {registrada.NumeroFactura}.";
            return RedirectToAction("Ver", "Facturas", new { id = registrada.FacturaId });
        }
        catch (ReglaNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return await MostrarFormulario(modelo, ct);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Anular(int id, string? motivo, CancellationToken ct)
    {
        try
        {
            await ventaService.AnularAsync(id, motivo, ct);
            TempData["Mensaje"] = "Venta anulada. Los productos volvieron al inventario.";
        }
        catch (ReglaNegocioException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Detalle), new { id });
    }

    private async Task<IActionResult> MostrarFormulario(NuevaVentaViewModel modelo, CancellationToken ct)
    {
        if (modelo.Renglones.Count == 0)
            modelo.Renglones.Add(new());

        // El cliente de contado viene seleccionado: en un colmado casi todas las ventas son de mostrador.
        var contado = await clienteService.AsegurarClienteDeContadoAsync(ct);
        if (modelo.ClienteId == 0)
            modelo.ClienteId = contado.Id;

        ViewBag.Clientes = (await clienteService.ObtenerTodosAsync(ct)).OrderBy(c => c.Nombre).ToList();
        ViewBag.Productos = (await productoService.ObtenerTodosAsync(ct)).OrderBy(p => p.Nombre).ToList();
        ViewBag.TasaItbis = ventaService.TasaItbis;
        return View("Nueva", modelo);
    }
}
