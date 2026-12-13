namespace SistemaPuntoVenta.Domain.Interfaces;

public interface IUnidadDeTrabajo
{
    /// <summary>Guarda todos los cambios pendientes en una sola transacción.</summary>
    Task<int> GuardarCambiosAsync(CancellationToken ct = default);
}
