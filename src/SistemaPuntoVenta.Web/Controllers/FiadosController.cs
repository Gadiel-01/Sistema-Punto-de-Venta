using Microsoft.AspNetCore.Mvc;
using SistemaPuntoVenta.Application.Creditos;
using SistemaPuntoVenta.Domain.Common;

namespace SistemaPuntoVenta.Web.Controllers;

/// <summary>Ventas fiadas: quién debe, cuánto, y el registro de abonos.</summary>
public class FiadosController(CreditoService creditoService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(await creditoService.ObtenerDeudoresAsync(ct));

    public async Task<IActionResult> Cuenta(int id, CancellationToken ct)
    {
        var cuenta = await creditoService.ObtenerCuentaAsync(id, ct);
        return cuenta is null ? NotFound() : View(cuenta);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Abonar(int id, decimal? monto, string? nota, CancellationToken ct)
    {
        try
        {
            var abono = await creditoService.RegistrarAbonoAsync(id, monto ?? 0, nota, ct);
            TempData["Mensaje"] = abono.PendienteRestante == 0
                ? $"Abono de RD$ {abono.Monto:N2} registrado. La cuenta quedó saldada."
                : $"Abono de RD$ {abono.Monto:N2} registrado. Todavía debe RD$ {abono.PendienteRestante:N2}.";
        }
        catch (ReglaNegocioException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Cuenta), new { id });
    }
}
