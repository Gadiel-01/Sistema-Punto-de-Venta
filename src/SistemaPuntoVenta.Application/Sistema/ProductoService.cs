using SistemaPuntoVenta.Domain.Entities;
using SistemaPuntoVenta.Domain.Interfaces;

namespace SistemaPuntoVenta.Application.System;

public class ProductoService
{
    private readonly IRepositorio<Producto> _repositorio;
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;

    public ProductoService(
        IRepositorio<Producto> repositorio,
        IUnidadDeTrabajo unidadDeTrabajo)
    {
        _repositorio = repositorio;
        _unidadDeTrabajo = unidadDeTrabajo;
    }

    public Task<IReadOnlyList<Producto>> ObtenerTodosAsync(
        CancellationToken ct = default)
    {
        return _repositorio.ObtenerTodosAsync(ct);
    }

    public Task<Producto?> ObtenerPorIdAsync(
        int id,
        CancellationToken ct = default)
    {
        return _repositorio.ObtenerPorIdAsync(id, ct);
    }

    public async Task AgregarAsync(
        Producto producto,
        CancellationToken ct = default)
    {
        _repositorio.Agregar(producto);
        await _unidadDeTrabajo.GuardarCambiosAsync(ct);
    }

    public async Task ActualizarAsync(
        Producto producto,
        CancellationToken ct = default)
    {
        _repositorio.Actualizar(producto);
        await _unidadDeTrabajo.GuardarCambiosAsync(ct);
    }

    public async Task EliminarAsync(
        int id,
        CancellationToken ct = default)
    {
        var producto = await _repositorio.ObtenerPorIdAsync(id, ct);

        if (producto is null)
            return;

        _repositorio.Eliminar(producto);
        await _unidadDeTrabajo.GuardarCambiosAsync(ct);
    }
}