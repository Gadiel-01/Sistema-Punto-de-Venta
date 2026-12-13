using SistemaPuntoVenta.Domain.Common;

namespace SistemaPuntoVenta.Domain.Entities;

public class Cliente : EntidadBase
{
    public string Nombre { get; set; } = string.Empty;
    public string? Cedula { get; set; }
    public string? Telefono { get; set; }
    public string? Direccion { get; set; }

    public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}
