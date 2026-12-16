using Microsoft.AspNetCore.Mvc;
using SistemaPuntoVenta.Application.System;
using SistemaPuntoVenta.Domain.Common;
using SistemaPuntoVenta.Domain.Entities;

namespace SistemaPuntoVenta.Web.Controllers;

public class ClientesController : Controller
{
    private readonly ClienteService _clienteService;

    public ClientesController(ClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var clientes = await _clienteService.ObtenerTodosAsync(ct);
        return View(clientes);
    }

    public async Task<IActionResult> Detalle(int id, CancellationToken ct)
    {
        var cliente = await _clienteService.ObtenerPorIdAsync(id, ct);

        if (cliente is null)
            return NotFound();

        return View(cliente);
    }

    public IActionResult Crear()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(Cliente cliente, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(cliente);

        await _clienteService.AgregarAsync(cliente, ct);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id, CancellationToken ct)
    {
        var cliente = await _clienteService.ObtenerPorIdAsync(id, ct);

        if (cliente is null)
            return NotFound();

        return View(cliente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Cliente cliente, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(cliente);

        await _clienteService.ActualizarAsync(cliente, ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        try
        {
            await _clienteService.EliminarAsync(id, ct);
            TempData["Mensaje"] = "Cliente eliminado.";
        }
        catch (ReglaNegocioException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}