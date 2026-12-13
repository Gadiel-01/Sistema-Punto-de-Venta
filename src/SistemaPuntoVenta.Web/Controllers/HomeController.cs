using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SistemaPuntoVenta.Application.Sistema;
using SistemaPuntoVenta.Web.Models;

namespace SistemaPuntoVenta.Web.Controllers;

// El servicio llega por inyección de dependencias (constructor).
public class HomeController(IResumenSistemaService resumen) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct) => View(await resumen.ObtenerAsync(ct));

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
