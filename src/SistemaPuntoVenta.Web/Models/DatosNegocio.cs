using System.ComponentModel.DataAnnotations;

namespace SistemaPuntoVenta.Web.Models;

/// <summary>Formulario para editar los datos del negocio (se guardan en la tabla Negocio).</summary>
public class DatosNegocio
{
    [Required(ErrorMessage = "Escribe el nombre del negocio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede pasar de 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "La dirección no puede pasar de 200 caracteres.")]
    public string? Direccion { get; set; }

    [StringLength(20, ErrorMessage = "El teléfono no puede pasar de 20 caracteres.")]
    [RegularExpression(@"^[0-9 ()+\-]*$", ErrorMessage = "El teléfono solo puede tener números, espacios, guiones y paréntesis.")]
    public string? Telefono { get; set; }

    [RegularExpression(@"^(\d{9}|\d{11}|\d{3}-\d{5}-\d{1}|\d{3}-\d{7}-\d{1})$", ErrorMessage = "El RNC debe tener 9 dígitos (o 11 si es una cédula). Puede llevar guiones.")]
    public string? Rnc { get; set; }
}
