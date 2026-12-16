using Microsoft.Extensions.DependencyInjection;
using SistemaPuntoVenta.Application.Creditos;
using SistemaPuntoVenta.Application.Facturas;
using SistemaPuntoVenta.Application.Inventario;
using SistemaPuntoVenta.Application.Negocios;
using SistemaPuntoVenta.Application.Sistema;
using SistemaPuntoVenta.Application.System;
using SistemaPuntoVenta.Application.Ventas;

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

        // Servicio del módulo 3
        services.AddTransient<VentaService>();

        // Servicio del módulo 4
        services.AddTransient<FacturaService>();

        // Datos del negocio (inicio y factura)
        services.AddTransient<NegocioService>();

        // Mejoras: entradas de mercancía, fiado y cifras del día
        services.AddTransient<EntradaMercanciaService>();
        services.AddTransient<CreditoService>();
        services.AddTransient<PanelService>();

        return services;
    }
}