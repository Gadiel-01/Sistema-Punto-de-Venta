namespace SistemaPuntoVenta.Web.Models;

/// <summary>Datos que se imprimen en el encabezado de la factura. Se cambian en appsettings.json.</summary>
public class DatosNegocio
{
    public string Nombre { get; set; } = "Colmado POS";
    public string? Direccion { get; set; }
    public string? Telefono { get; set; }
    public string? Rnc { get; set; }
}
