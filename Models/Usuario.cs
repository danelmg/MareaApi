using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace MareaApi.Models;

// El nombre de usuario no se puede repetir
[Index(nameof(NombreUsuario), IsUnique = true)]
public class Usuario
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    // Con lo que inicia sesión
    [Required]
    [MaxLength(50)]
    public string NombreUsuario { get; set; } = string.Empty;

    // Nunca se guarda la contraseña tal cual, solo su hash 
    // JsonIgnore evita que la API la regrese en las respuestas.
    [JsonIgnore]
    [MaxLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    // mesero, cajero o admin
    [Required]
    [MaxLength(20)]
    public string Rol { get; set; } = string.Empty;

    // false = usuario eliminado 
    public bool Activo { get; set; } = true;

    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
}
