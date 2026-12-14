using SistemaPuntoVenta.Domain.Entities;
using SistemaPuntoVenta.Domain.Interfaces;

namespace SistemaPuntoVenta.Application.System;

public class ClienteService
{
    private readonly IRepositorio<Cliente> _repositorio;
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;

    public ClienteService(
        IRepositorio<Cliente> repositorio,
        IUnidadDeTrabajo unidadDeTrabajo)
    {
        _repositorio = repositorio;
        _unidadDeTrabajo = unidadDeTrabajo;
    }

    public Task<IReadOnlyList<Cliente>> ObtenerTodosAsync(
        CancellationToken ct = default)
    {
        return _repositorio.ObtenerTodosAsync(ct);
    }

    public Task<Cliente?> ObtenerPorIdAsync(
        int id,
        CancellationToken ct = default)
    {
        return _repositorio.ObtenerPorIdAsync(id, ct);
    }

    public async Task AgregarAsync(
        Cliente cliente,
        CancellationToken ct = default)
    {
        _repositorio.Agregar(cliente);
        await _unidadDeTrabajo.GuardarCambiosAsync(ct);
    }

    public async Task ActualizarAsync(
        Cliente cliente,
        CancellationToken ct = default)
    {
        _repositorio.Actualizar(cliente);
        await _unidadDeTrabajo.GuardarCambiosAsync(ct);
    }

    public async Task EliminarAsync(
        int id,
        CancellationToken ct = default)
    {
        var cliente = await _repositorio.ObtenerPorIdAsync(id, ct);

        if (cliente is null)
            return;

        _repositorio.Eliminar(cliente);
        await _unidadDeTrabajo.GuardarCambiosAsync(ct);
    }
}