using SistemaPuntoVenta.Domain.Entities;

namespace SistemaPuntoVenta.Infrastructure.Persistence;

/// <summary>
/// Seed: datos que se insertan con la migración. Los Id y valores son fijos
/// para que EF no detecte cambios en cada migración.
/// </summary>
internal static class DatosIniciales
{
    public static readonly Categoria[] Categorias =
    [
        new() { Id = 1, Nombre = "Abarrotes", Descripcion = "Arroz, habichuelas, aceite y otros básicos" },
        new() { Id = 2, Nombre = "Bebidas", Descripcion = "Refrescos, jugos, agua y maltas" },
        new() { Id = 3, Nombre = "Lácteos", Descripcion = "Leche, quesos y yogurt" },
        new() { Id = 4, Nombre = "Embutidos", Descripcion = "Salami, jamón y salchichas" },
        new() { Id = 5, Nombre = "Limpieza", Descripcion = "Detergentes, cloro y jabón de cuaba" },
        new() { Id = 6, Nombre = "Cuidado personal", Descripcion = "Jabón, pasta dental y similares" }
    ];

    public static readonly Producto[] Productos =
    [
        P(1, "ABA-001", "Arroz selecto", "Libra", 38m, 200m, 1),
        P(2, "ABA-002", "Habichuelas rojas", "Libra", 75m, 80m, 1),
        P(3, "ABA-003", "Aceite de soya 16 oz", "Botella", 95m, 48m, 1),
        P(4, "BEB-001", "Refresco 2 litros", "Unidad", 110m, 36m, 2),
        P(5, "BEB-002", "Agua 16 oz", "Unidad", 20m, 100m, 2),
        P(6, "LAC-001", "Leche entera 1 litro", "Unidad", 85m, 30m, 3),
        P(7, "EMB-001", "Salami", "Libra", 120m, 25m, 4),
        P(8, "LIM-001", "Jabón de cuaba", "Unidad", 30m, 60m, 5),
        P(9, "PER-001", "Pasta dental", "Unidad", 90m, 24m, 6)
    ];

    public static readonly Cliente[] Clientes =
    [
        new() { Id = 1, Nombre = "Cliente de contado" }
    ];

    private static Producto P(int id, string codigo, string nombre, string unidad,
                              decimal precio, decimal stock, int categoriaId) =>
        new()
        {
            Id = id, Codigo = codigo, Nombre = nombre, UnidadMedida = unidad,
            PrecioVenta = precio, Stock = stock, CategoriaId = categoriaId
        };
}
