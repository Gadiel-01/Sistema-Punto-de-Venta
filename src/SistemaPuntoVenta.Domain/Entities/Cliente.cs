using SistemaPuntoVenta.Domain.Common;

namespace SistemaPuntoVenta.Domain.Entities;

public class Cliente : EntidadBase
{
    /// <summary>Nombre del cliente genérico para ventas de mostrador (no se puede vender fiado a él).</summary>
    public const string NombreContado = "Cliente de contado";

    public bool EsDeContado => Nombre == NombreContado;

    public string Nombre { get; set; } = string.Empty;
    public string? Cedula { get; set; }
    public string? Telefono { get; set; }
    public string? Direccion { get; set; }

    public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}
