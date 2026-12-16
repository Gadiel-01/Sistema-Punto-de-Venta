using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SistemaPuntoVenta.Application.Negocios;
using SistemaPuntoVenta.Application.Sistema;
using SistemaPuntoVenta.Web.Models;

namespace SistemaPuntoVenta.Web.Controllers;

// El servicio llega por inyección de dependencias (constructor).
public class HomeController(IResumenSistemaService resumen, NegocioService negocioService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var datos = await resumen.ObtenerAsync(ct);
        ViewBag.Negocio = await negocioService.ObtenerAsync(ct);
        return View(datos);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
