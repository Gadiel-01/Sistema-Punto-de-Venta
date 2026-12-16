using SistemaPuntoVenta.Domain.Common;
using SistemaPuntoVenta.Domain.Entities;
using SistemaPuntoVenta.Domain.Interfaces;

namespace SistemaPuntoVenta.Application.Negocios;

/// <summary>Lee y modifica los datos del colmado (una sola fila en la tabla Negocio).</summary>
public class NegocioService(IRepositorio<Negocio> repositorio, IUnidadDeTrabajo unidadDeTrabajo)
{
    public const string NombrePorDefecto = "Colmado JRG";

    public async Task<Negocio> ObtenerAsync(CancellationToken ct = default) =>
        await repositorio.ObtenerPorIdAsync(Negocio.IdUnico, ct)
        ?? new Negocio { Id = Negocio.IdUnico, Nombre = NombrePorDefecto };

    public async Task ActualizarAsync(string nombre, string? direccion, string? telefono, string? rnc, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ReglaNegocioException("El nombre del negocio es obligatorio.");

        // El RNC se guarda solo con dígitos: 9 (empresa) u 11 (cédula de persona física).
        var rncLimpio = Limpiar(rnc)?.Replace("-", "").Replace(" ", "");
        if (rncLimpio is not null && (!rncLimpio.All(char.IsAsciiDigit) || rncLimpio.Length is not (9 or 11)))
            throw new ReglaNegocioException("El RNC debe tener 9 dígitos (o 11 si es una cédula).");

        var negocio = await repositorio.ObtenerPorIdAsync(Negocio.IdUnico, ct);
        var esNuevo = negocio is null;
        negocio ??= new Negocio { Id = Negocio.IdUnico };

        negocio.Nombre = nombre.Trim();
        negocio.Direccion = Limpiar(direccion);
        negocio.Telefono = Limpiar(telefono);
        negocio.Rnc = rncLimpio;

        if (esNuevo)
            repositorio.Agregar(negocio);

        await unidadDeTrabajo.GuardarCambiosAsync(ct);
    }

    private static string? Limpiar(string? valor) => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
