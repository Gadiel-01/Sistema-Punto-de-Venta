using SistemaPuntoVenta.Application;
using SistemaPuntoVenta.Application.Ventas;
using SistemaPuntoVenta.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Configuración personal de cada integrante (no se sube a GitHub). Sustituye a appsettings.json.
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

// Inyección de dependencias: cada capa registra sus propios servicios.
builder.Services.AddControllersWithViews(opciones =>
{
    // Mensajes de validación en español.
    var m = opciones.ModelBindingMessageProvider;
    m.SetValueMustNotBeNullAccessor(_ => "Este campo es obligatorio.");
    m.SetValueMustBeANumberAccessor(campo => $"{campo} debe ser un número.");
    m.SetAttemptedValueIsInvalidAccessor((valor, campo) => $"El valor '{valor}' no es válido para {campo}.");
});
builder.Services.AddApplication();
// Tasa de ITBIS: 18 % salvo que se indique otra en "Ventas:TasaItbis".
builder.Services.AddSingleton(new OpcionesVenta(builder.Configuration.GetValue("Ventas:TasaItbis", 0.18m)));
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Configuration.GetValue<bool>("BaseDeDatos:AplicarMigracionesAlIniciar"))
{
    await app.Services.AplicarMigracionesAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
// Formato dominicano en todas las PC: el punto es el separador decimal.
app.UseRequestLocalization("es-DO");
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
