using SistemaPuntoVenta.Application.Abstractions;

namespace SistemaPuntoVenta.Infrastructure.Services;

public class RelojSistema : IRelojSistema
{
    public DateTime Ahora => DateTime.Now;
}
