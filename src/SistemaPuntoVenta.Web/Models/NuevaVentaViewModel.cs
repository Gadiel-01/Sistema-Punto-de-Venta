namespace SistemaPuntoVenta.Web.Models;

public class NuevaVentaViewModel
{
    public int ClienteId { get; set; }

    /// <summary>Venta fiada: el cliente paga después.</summary>
    public bool EsCredito { get; set; }

    /// <summary>Lo que entrega el cliente (opcional, solo para calcular la devuelta).</summary>
    public decimal? MontoRecibido { get; set; }

    public List<RenglonVenta> Renglones { get; set; } = [new()];
}

public class RenglonVenta
{
    public int? ProductoId { get; set; }
    public decimal? Cantidad { get; set; }
}
