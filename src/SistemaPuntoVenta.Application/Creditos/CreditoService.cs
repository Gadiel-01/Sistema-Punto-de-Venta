using SistemaPuntoVenta.Application.Abstractions;
using SistemaPuntoVenta.Domain.Common;
using SistemaPuntoVenta.Domain.Entities;
using SistemaPuntoVenta.Domain.Interfaces;

namespace SistemaPuntoVenta.Application.Creditos;

/// <summary>Un cliente que debe dinero por ventas fiadas.</summary>
public record Deudor(Cliente Cliente, int Ventas, decimal Pendiente, DateTime DesdeFecha);

/// <summary>Estado de cuenta de un cliente: todas sus ventas fiadas.</summary>
public record CuentaCliente(Cliente Cliente, IReadOnlyList<Venta> Ventas, decimal Pendiente);

public record AbonoRegistrado(decimal Monto, decimal PendienteRestante);

/// <summary>Ventas a crédito (fiado): quién debe y cuánto, y el registro de abonos.</summary>
public class CreditoService(
    IVentaRepositorio ventas,
    IRepositorio<Cliente> clientes,
    IRepositorio<Abono> abonos,
    IUnidadDeTrabajo unidadDeTrabajo,
    IRelojSistema reloj)
{
    public async Task<IReadOnlyList<Deudor>> ObtenerDeudoresAsync(CancellationToken ct = default)
    {
        var creditos = await ventas.ObtenerCreditosAsync(null, ct);

        return creditos
            .Where(v => v.Pendiente > 0)
            .GroupBy(v => v.ClienteId)
            .Select(g => new Deudor(g.First().Cliente!, g.Count(), g.Sum(v => v.Pendiente), g.Min(v => v.Fecha)))
            .OrderByDescending(d => d.Pendiente)
            .ToList();
    }

    public async Task<decimal> ObtenerTotalPorCobrarAsync(CancellationToken ct = default) =>
        (await ventas.ObtenerCreditosAsync(null, ct)).Sum(v => v.Pendiente);

    public async Task<CuentaCliente?> ObtenerCuentaAsync(int clienteId, CancellationToken ct = default)
    {
        var cliente = await clientes.ObtenerPorIdAsync(clienteId, ct);
        if (cliente is null)
            return null;

        var creditos = await ventas.ObtenerCreditosAsync(clienteId, ct);
        return new CuentaCliente(cliente, creditos.OrderByDescending(v => v.Fecha).ToList(), creditos.Sum(v => v.Pendiente));
    }

    /// <summary>El abono se aplica a las ventas más viejas primero.</summary>
    public async Task<AbonoRegistrado> RegistrarAbonoAsync(int clienteId, decimal monto, string? nota, CancellationToken ct = default)
    {
        if (monto <= 0 || decimal.Round(monto, 2) != monto)
            throw new ReglaNegocioException("El abono debe ser mayor que cero y con 2 decimales como máximo.");

        nota = string.IsNullOrWhiteSpace(nota) ? null : nota.Trim();
        if (nota is { Length: > 200 })
            throw new ReglaNegocioException("La nota no puede pasar de 200 caracteres.");

        var pendienteTotal = 0m;

        await unidadDeTrabajo.EjecutarEnTransaccionAsync(async () =>
        {
            var creditos = (await ventas.ObtenerCreditosAsync(clienteId, ct)).Where(v => v.Pendiente > 0).ToList();
            pendienteTotal = creditos.Sum(v => v.Pendiente);

            if (pendienteTotal == 0)
                throw new ReglaNegocioException("Este cliente no tiene deudas pendientes.");

            if (monto > pendienteTotal)
                throw new ReglaNegocioException($"El abono (RD$ {monto:N2}) es mayor que lo que debe (RD$ {pendienteTotal:N2}).");

            var restante = monto;
            foreach (var venta in creditos)
            {
                if (restante == 0)
                    break;

                var aplicado = Math.Min(restante, venta.Pendiente);
                abonos.Agregar(new Abono { VentaId = venta.Id, Monto = aplicado, Fecha = reloj.Ahora, Nota = nota });
                restante -= aplicado;
            }

            await unidadDeTrabajo.GuardarCambiosAsync(ct);
        }, ct);

        return new AbonoRegistrado(monto, pendienteTotal - monto);
    }
}
