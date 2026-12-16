using SistemaPuntoVenta.Domain.Common;

namespace SistemaPuntoVenta.Domain.Entities;

/// <summary>Datos del colmado que salen en el inicio y en la factura. Hay una sola fila (Id = 1).</summary>
public class Negocio : EntidadBase
{
    public const int IdUnico = 1;

    public string Nombre { get; set; } = string.Empty;
    public string? Direccion { get; set; }
    public string? Telefono { get; set; }
    public string? Rnc { get; set; }
}
