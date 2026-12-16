using SistemaPuntoVenta.Application.Abstractions;
using SistemaPuntoVenta.Domain.Common;
using SistemaPuntoVenta.Domain.Entities;
using SistemaPuntoVenta.Domain.Interfaces;

namespace SistemaPuntoVenta.Application.Inventario;

/// <summary>Registra la mercancía que llega al colmado y la suma al inventario.</summary>
public class EntradaMercanciaService(
    IEntradaMercanciaRepositorio entradas,
    IRepositorio<Producto> productos,
    IUnidadDeTrabajo unidadDeTrabajo,
    IRelojSistema reloj)
{
    public const decimal CantidadMaxima = 100000m;

    public Task<IReadOnlyList<EntradaMercancia>> ObtenerRecientesAsync(int cantidad = 30, CancellationToken ct = default) =>
        entradas.ObtenerRecientesAsync(cantidad, ct);

    /// <summary>Devuelve el producto con su existencia ya actualizada.</summary>
    public async Task<Producto> RegistrarAsync(int productoId, decimal cantidad, string? nota, CancellationToken ct = default)
    {
        if (productoId <= 0)
            throw new ReglaNegocioException("Selecciona un producto.");

        if (cantidad <= 0 || decimal.Round(cantidad, 2) != cantidad)
            throw new ReglaNegocioException("La cantidad debe ser mayor que cero y con 2 decimales como máximo.");

        if (cantidad > CantidadMaxima)
            throw new ReglaNegocioException($"La cantidad no puede pasar de {CantidadMaxima:N0}. Revisa que no sea un error al escribir.");

        nota = string.IsNullOrWhiteSpace(nota) ? null : nota.Trim();
        if (nota is { Length: > 200 })
            throw new ReglaNegocioException("La nota no puede pasar de 200 caracteres.");

        Producto producto = null!;

        await unidadDeTrabajo.EjecutarEnTransaccionAsync(async () =>
        {
            producto = await productos.ObtenerPorIdAsync(productoId, ct)
                ?? throw new ReglaNegocioException("El producto ya no existe.");

            producto.AgregarStock(cantidad);
            entradas.Agregar(new EntradaMercancia
            {
                ProductoId = productoId,
                Cantidad = cantidad,
                Nota = nota,
                Fecha = reloj.Ahora
            });
            await unidadDeTrabajo.GuardarCambiosAsync(ct);
        }, ct);

        return producto;
    }
}
