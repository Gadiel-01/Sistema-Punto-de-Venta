using SistemaPuntoVenta.Application.Abstractions;
using SistemaPuntoVenta.Domain.Entities;
using SistemaPuntoVenta.Domain.Interfaces;

namespace SistemaPuntoVenta.Application.Sistema;

/// <summary>Cuenta los registros principales; sirve para comprobar que la base de datos responde.</summary>
public class ResumenSistemaService(
    IRepositorio<Categoria> categorias,
    IRepositorio<Producto> productos,
    IRepositorio<Cliente> clientes,
    IRepositorio<Venta> ventas,
    IRelojSistema reloj) : IResumenSistemaService
{
    public async Task<ResumenSistema> ObtenerAsync(CancellationToken ct = default) =>
        // Las consultas van una tras otra: un DbContext no admite consultas en paralelo.
        new(await categorias.ContarAsync(ct),
            await productos.ContarAsync(ct),
            await clientes.ContarAsync(ct),
            await ventas.ContarAsync(ct),
            reloj.Ahora);
}
