namespace SistemaPuntoVenta.Application.Ventas;

/// <summary>Lo que pide el usuario en un renglón. El precio no viene aquí: se toma de la base de datos.</summary>
public record LineaVenta(int ProductoId, decimal Cantidad);
