using Microsoft.AspNetCore.Mvc;
using SistemaPuntoVenta.Application.System;
using SistemaPuntoVenta.Domain.Entities;

namespace SistemaPuntoVenta.Web.Controllers;

public class ProductosController : Controller
{
    private readonly ProductoService _productoService;

    public ProductosController(ProductoService productoService)
    {
        _productoService = productoService;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var productos = await _productoService.ObtenerTodosAsync(ct);
        return View(productos);
    }

    public async Task<IActionResult> Detalle(int id, CancellationToken ct)
    {
        var producto = await _productoService.ObtenerPorIdAsync(id, ct);

        if (producto is null)
            return NotFound();

        return View(producto);
    }

    public IActionResult Crear()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(Producto producto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(producto);

        await _productoService.AgregarAsync(producto, ct);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id, CancellationToken ct)
    {
        var producto = await _productoService.ObtenerPorIdAsync(id, ct);

        if (producto is null)
            return NotFound();

        return View(producto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Producto producto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(producto);

        await _productoService.ActualizarAsync(producto, ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        await _productoService.EliminarAsync(id, ct);
        return RedirectToAction(nameof(Index));
    }
}