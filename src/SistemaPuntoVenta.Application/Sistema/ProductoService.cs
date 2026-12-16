using SistemaPuntoVenta.Domain.Common;
using SistemaPuntoVenta.Domain.Entities;
using SistemaPuntoVenta.Domain.Interfaces;

namespace SistemaPuntoVenta.Application.System;

public class ProductoService
{
    private readonly IRepositorio<Producto> _repositorio;
    private readonly IRepositorio<DetalleVenta> _detalles;
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;

    public ProductoService(
        IRepositorio<Producto> repositorio,
        IRepositorio<DetalleVenta> detalles,
        IUnidadDeTrabajo unidadDeTrabajo)
    {
        _repositorio = repositorio;
        _detalles = detalles;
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

        if (await _detalles.ExisteAsync(d => d.ProductoId == id, ct))
            throw new ReglaNegocioException(
                $"No se puede eliminar \"{producto.Nombre}\" porque ya se ha vendido. Las ventas anteriores necesitan seguir mostrándolo.");

        _repositorio.Eliminar(producto);
        await _unidadDeTrabajo.GuardarCambiosAsync(ct);
    }
}