using Microsoft.Extensions.DependencyInjection;
using SistemaPuntoVenta.Application.Sistema;

namespace SistemaPuntoVenta.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Transient: no guarda estado, se crea una instancia cada vez que se pide.
        services.AddTransient<IResumenSistemaService, ResumenSistemaService>();
        return services;
    }
}
