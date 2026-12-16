using Microsoft.AspNetCore.Mvc;
using SistemaPuntoVenta.Application.Inventario;
using SistemaPuntoVenta.Application.System;
using SistemaPuntoVenta.Domain.Common;

namespace SistemaPuntoVenta.Web.Controllers;

/// <summary>Entrada de mercancía: cuando llega un pedido, se suma al inventario.</summary>
public class EntradasController(EntradaMercanciaService entradaService, ProductoService productoService) : Controller
{
    public async Task<IActionResult> Index(int? productoId, CancellationToken ct)
    {
        ViewBag.ProductoId = productoId;
        return await MostrarAsync(ct);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Registrar(int productoId, decimal? cantidad, string? nota, CancellationToken ct)
    {
        try
        {
            var producto = await entradaService.RegistrarAsync(productoId, cantidad ?? 0, nota, ct);
            TempData["Mensaje"] = $"Entraron {cantidad:0.##} {producto.UnidadMedida} de {producto.Nombre}. Ahora hay {producto.Stock:0.##}.";
            return RedirectToAction(nameof(Index));
        }
        catch (ReglaNegocioException ex)
        {
            // Se vuelve a mostrar el formulario con lo que escribió la persona.
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewBag.ProductoId = productoId;
            ViewBag.Cantidad = cantidad;
            ViewBag.Nota = nota;
            return await MostrarAsync(ct);
        }
    }

    private async Task<IActionResult> MostrarAsync(CancellationToken ct)
    {
        ViewBag.Productos = (await productoService.ObtenerTodosAsync(ct)).OrderBy(p => p.Nombre).ToList();
        return View("Index", await entradaService.ObtenerRecientesAsync(30, ct));
    }
}
