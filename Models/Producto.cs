using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace MareaApi.Models;

public class Producto
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    // Ejemplo: Bebidas, Cocteles, Platillos
    [Required]
    [MaxLength(50)]
    public string Categoria { get; set; } = string.Empty;

    // Dinero siempre como decimal con 2 dígitos 
    [Precision(10, 2)]
    public decimal Precio { get; set; }

    // ruta de la foto del producto o puede ir vacio
    [MaxLength(255)]
    public string? ImagenUrl { get; set; }

    // false = no aparece en el menú hoy (por ejemplo, se acabó)
    public bool Disponible { get; set; } = true;

    // false = producto eliminado (borrado lógico)
    public bool Activo { get; set; } = true;
}
