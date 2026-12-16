using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SistemaPuntoVenta.Application.Abstractions;
using SistemaPuntoVenta.Domain.Interfaces;
using SistemaPuntoVenta.Infrastructure.Persistence;
using SistemaPuntoVenta.Infrastructure.Services;

namespace SistemaPuntoVenta.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var cadena = configuration.GetConnectionString("ColmadoPOS")
            ?? throw new InvalidOperationException("Falta la cadena de conexión 'ColmadoPOS'.");

        // Scoped (una instancia por petición web): AddDbContext lo registra así.
        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(cadena));

        // Scoped: comparten el mismo DbContext dentro de una petición.
        services.AddScoped(typeof(IRepositorio<>), typeof(Repositorio<>));
        services.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>();
        services.AddScoped<IVentaRepositorio, VentaRepositorio>();
        services.AddScoped<IFacturaRepositorio, FacturaRepositorio>();
        services.AddScoped<IEntradaMercanciaRepositorio, EntradaMercanciaRepositorio>();
        services.AddScoped<IGeneradorNumeroFactura, GeneradorNumeroFactura>();

        // Singleton: no tiene estado, una sola instancia para toda la aplicación.
        services.AddSingleton<IRelojSistema, RelojSistema>();

        return services;
    }

    /// <summary>Crea la base de datos (si no existe) y aplica las migraciones pendientes.</summary>
    public static async Task AplicarMigracionesAsync(this IServiceProvider services)
    {
        // El DbContext es Scoped: fuera de una petición hay que crear el alcance a mano.
        using var scope = services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    }
}
