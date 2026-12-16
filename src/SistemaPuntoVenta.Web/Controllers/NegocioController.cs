using Microsoft.AspNetCore.Mvc;
using SistemaPuntoVenta.Application.Negocios;
using SistemaPuntoVenta.Domain.Common;
using SistemaPuntoVenta.Web.Models;

namespace SistemaPuntoVenta.Web.Controllers;

public class NegocioController(NegocioService negocioService) : Controller
{
    public async Task<IActionResult> Editar(CancellationToken ct)
    {
        var negocio = await negocioService.ObtenerAsync(ct);
        return View(new DatosNegocio
        {
            Nombre = negocio.Nombre,
            Direccion = negocio.Direccion,
            Telefono = negocio.Telefono,
            Rnc = negocio.Rnc
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(DatosNegocio datos, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(datos);

        try
        {
            await negocioService.ActualizarAsync(datos.Nombre, datos.Direccion, datos.Telefono, datos.Rnc, ct);
        }
        catch (ReglaNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(datos);
        }

        TempData["Mensaje"] = "Datos del negocio guardados.";
        return RedirectToAction("Index", "Home");
    }
}
