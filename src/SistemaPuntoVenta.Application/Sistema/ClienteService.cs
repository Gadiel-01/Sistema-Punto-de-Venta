using SistemaPuntoVenta.Domain.Common;
using SistemaPuntoVenta.Domain.Entities;
using SistemaPuntoVenta.Domain.Interfaces;

namespace SistemaPuntoVenta.Application.System;

public class ClienteService
{
    private readonly IRepositorio<Cliente> _repositorio;
    private readonly IRepositorio<Venta> _ventas;
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;

    public ClienteService(
        IRepositorio<Cliente> repositorio,
        IRepositorio<Venta> ventas,
        IUnidadDeTrabajo unidadDeTrabajo)
    {
        _repositorio = repositorio;
        _ventas = ventas;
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

    /// <summary>Devuelve el cliente de contado; si no existe (alguien lo borró) lo vuelve a crear.</summary>
    public async Task<Cliente> AsegurarClienteDeContadoAsync(CancellationToken ct = default)
    {
        var todos = await _repositorio.ObtenerTodosAsync(ct);
        var existente = todos.FirstOrDefault(c => c.EsDeContado);
        if (existente is not null)
            return existente;

        var nuevo = new Cliente { Nombre = Cliente.NombreContado };
        _repositorio.Agregar(nuevo);
        await _unidadDeTrabajo.GuardarCambiosAsync(ct);
        return nuevo;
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

        if (cliente.EsDeContado)
            throw new ReglaNegocioException("El cliente de contado no se puede eliminar: se usa en las ventas de mostrador.");

        if (await _ventas.ExisteAsync(v => v.ClienteId == id, ct))
            throw new ReglaNegocioException(
                $"No se puede eliminar a \"{cliente.Nombre}\" porque tiene ventas registradas.");

        _repositorio.Eliminar(cliente);
        await _unidadDeTrabajo.GuardarCambiosAsync(ct);
    }
}