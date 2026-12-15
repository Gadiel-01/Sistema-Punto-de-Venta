namespace SistemaPuntoVenta.Domain.Interfaces;

public interface IUnidadDeTrabajo
{
    /// <summary>Guarda todos los cambios pendientes en una sola transacción.</summary>
    Task<int> GuardarCambiosAsync(CancellationToken ct = default);

    /// <summary>
    /// Ejecuta la operación dentro de una única transacción: o se guarda todo, o no se guarda nada.
    /// </summary>
    Task EjecutarEnTransaccionAsync(Func<Task> operacion, CancellationToken ct = default);
}
