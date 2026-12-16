using Microsoft.AspNetCore.Mvc;
using SistemaPuntoVenta.Application.System;
using SistemaPuntoVenta.Domain.Common;
using SistemaPuntoVenta.Domain.Entities;

namespace SistemaPuntoVenta.Web.Controllers;

public class CategoriasController : Controller
{
    private readonly CategoriaService _categoriaService;

    public CategoriasController(CategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var categorias = await _categoriaService.ObtenerTodosAsync(ct);
        return View(categorias);
    }

    public async Task<IActionResult> Detalle(int id, CancellationToken ct)
    {
        var categoria = await _categoriaService.ObtenerPorIdAsync(id, ct);

        if (categoria is null)
            return NotFound();

        return View(categoria);
    }

    public IActionResult Crear()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(Categoria categoria, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(categoria);

        await _categoriaService.AgregarAsync(categoria, ct);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id, CancellationToken ct)
    {
        var categoria = await _categoriaService.ObtenerPorIdAsync(id, ct);

        if (categoria is null)
            return NotFound();

        return View(categoria);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Categoria categoria, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(categoria);

        await _categoriaService.ActualizarAsync(categoria, ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        try
        {
            await _categoriaService.EliminarAsync(id, ct);
            TempData["Mensaje"] = "Categoría eliminada.";
        }
        catch (ReglaNegocioException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}