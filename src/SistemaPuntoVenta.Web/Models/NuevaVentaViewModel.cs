namespace SistemaPuntoVenta.Web.Models;

public class NuevaVentaViewModel
{
    public int ClienteId { get; set; }
    public List<RenglonVenta> Renglones { get; set; } = [new()];
}

public class RenglonVenta
{
    public int? ProductoId { get; set; }
    public decimal? Cantidad { get; set; }
}
