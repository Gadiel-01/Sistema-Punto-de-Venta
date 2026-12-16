using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaPuntoVenta.Application.System;
using SistemaPuntoVenta.Domain.Common;
using SistemaPuntoVenta.Domain.Entities;

namespace SistemaPuntoVenta.Web.Controllers;

public class ProductosController : Controller
{
    private readonly ProductoService _productoService;
    private readonly CategoriaService _categoriaService;

    public ProductosController(ProductoService productoService, CategoriaService categoriaService)
    {
        _productoService = productoService;
        _categoriaService = categoriaService;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var productos = await _productoService.ObtenerTodosAsync(ct);
        ViewBag.Categorias = await NombresDeCategoriasAsync(ct);
        return View(productos);
    }

    public async Task<IActionResult> Detalle(int id, CancellationToken ct)
    {
        var producto = await _productoService.ObtenerPorIdAsync(id, ct);

        if (producto is null)
            return NotFound();

        ViewBag.Categorias = await NombresDeCategoriasAsync(ct);
        return View(producto);
    }

    public async Task<IActionResult> Crear(CancellationToken ct)
    {
        await CargarListaCategoriasAsync(null, ct);
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(Producto producto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            await CargarListaCategoriasAsync(producto.CategoriaId, ct);
            return View(producto);
        }

        await _productoService.AgregarAsync(producto, ct);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id, CancellationToken ct)
    {
        var producto = await _productoService.ObtenerPorIdAsync(id, ct);

        if (producto is null)
            return NotFound();

        await CargarListaCategoriasAsync(producto.CategoriaId, ct);
        return View(producto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Producto producto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            await CargarListaCategoriasAsync(producto.CategoriaId, ct);
            return View(producto);
        }

        await _productoService.ActualizarAsync(producto, ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        try
        {
            await _productoService.EliminarAsync(id, ct);
            TempData["Mensaje"] = "Producto eliminado.";
        }
        catch (ReglaNegocioException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    // id -> nombre, para mostrar el nombre de la categoría en vez del número.
    private async Task<Dictionary<int, string>> NombresDeCategoriasAsync(CancellationToken ct) =>
        (await _categoriaService.ObtenerTodosAsync(ct)).ToDictionary(c => c.Id, c => c.Nombre);

    private async Task CargarListaCategoriasAsync(int? seleccionada, CancellationToken ct)
    {
        var categorias = (await _categoriaService.ObtenerTodosAsync(ct)).OrderBy(c => c.Nombre).ToList();
        ViewBag.ListaCategorias = new SelectList(categorias, nameof(Categoria.Id), nameof(Categoria.Nombre), seleccionada);
    }
}
