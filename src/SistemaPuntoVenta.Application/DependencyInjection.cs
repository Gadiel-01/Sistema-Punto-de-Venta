using Microsoft.Extensions.DependencyInjection;
using SistemaPuntoVenta.Application.Sistema;
using SistemaPuntoVenta.Application.System;

namespace SistemaPuntoVenta.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Servicio existente
        services.AddTransient<IResumenSistemaService, ResumenSistemaService>();

        // Servicios del módulo 2
        services.AddTransient<ProductoService>();
        services.AddTransient<CategoriaService>();
        services.AddTransient<ClienteService>();

        return services;
    }
}