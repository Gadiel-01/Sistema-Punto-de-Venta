namespace SistemaPuntoVenta.Domain.Reportes;

/// <summary>Resumen de lo vendido de un producto en un período.</summary>
public record ProductoVendido(string Nombre, string UnidadMedida, decimal Cantidad, decimal Total);
