namespace SistemaPuntoVenta.Domain.Common;

/// <summary>Se incumplió una regla del negocio. El mensaje se muestra al usuario.</summary>
public class ReglaNegocioException(string mensaje) : Exception(mensaje);
