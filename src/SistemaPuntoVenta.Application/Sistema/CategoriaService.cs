using SistemaPuntoVenta.Domain.Common;
using SistemaPuntoVenta.Domain.Entities;
using SistemaPuntoVenta.Domain.Interfaces;

namespace SistemaPuntoVenta.Application.System;

public class CategoriaService
{
    private readonly IRepositorio<Categoria> _repositorio;
    private readonly IRepositorio<Producto> _productos;
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;

    public CategoriaService(
        IRepositorio<Categoria> repositorio,
        IRepositorio<Producto> productos,
        IUnidadDeTrabajo unidadDeTrabajo)
    {
        _repositorio = repositorio;
        _productos = productos;
        _unidadDeTrabajo = unidadDeTrabajo;
    }

    public Task<IReadOnlyList<Categoria>> ObtenerTodosAsync(
        CancellationToken ct = default)
    {
        return _repositorio.ObtenerTodosAsync(ct);
    }

    public Task<Categoria?> ObtenerPorIdAsync(
        int id,
        CancellationToken ct = default)
    {
        return _repositorio.ObtenerPorIdAsync(id, ct);
    }

    public async Task AgregarAsync(
        Categoria categoria,
        CancellationToken ct = default)
    {
        _repositorio.Agregar(categoria);
        await _unidadDeTrabajo.GuardarCambiosAsync(ct);
    }

    public async Task ActualizarAsync(
        Categoria categoria,
        CancellationToken ct = default)
    {
        _repositorio.Actualizar(categoria);
        await _unidadDeTrabajo.GuardarCambiosAsync(ct);
    }

    public async Task EliminarAsync(
        int id,
        CancellationToken ct = default)
    {
        var categoria = await _repositorio.ObtenerPorIdAsync(id, ct);

        if (categoria is null)
            return;

        if (await _productos.ExisteAsync(p => p.CategoriaId == id, ct))
            throw new ReglaNegocioException(
                $"No se puede eliminar la categoría \"{categoria.Nombre}\" porque tiene productos. Cámbiales la categoría primero.");

        _repositorio.Eliminar(categoria);
        await _unidadDeTrabajo.GuardarCambiosAsync(ct);
    }
}