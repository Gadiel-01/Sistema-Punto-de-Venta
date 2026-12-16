using Microsoft.AspNetCore.Mvc;
using SistemaPuntoVenta.Application.Facturas;
using SistemaPuntoVenta.Application.Negocios;
using SistemaPuntoVenta.Domain.Common;

namespace SistemaPuntoVenta.Web.Controllers;

public class FacturasController(FacturaService facturaService, NegocioService negocioService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(await facturaService.ObtenerListadoAsync(ct));

    // Vista de la factura; también es la vista imprimible.
    public async Task<IActionResult> Ver(int id, CancellationToken ct)
    {
        var factura = await facturaService.ObtenerAsync(id, ct);
        if (factura is null)
            return NotFound();

        ViewBag.Negocio = await negocioService.ObtenerAsync(ct);
        return View(factura);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Generar(int ventaId, CancellationToken ct)
    {
        try
        {
            var id = await facturaService.GenerarParaVentaAsync(ventaId, ct);
            return RedirectToAction(nameof(Ver), new { id });
        }
        catch (ReglaNegocioException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("Index", "Ventas");
        }
    }
}
