using System.ComponentModel.DataAnnotations;

namespace MareaApi.Dtos;

// Es para recibir los datos del usuario desde el front
// lo usamos en vez del modelo porque el modelo no deja recibir la contraseña
public class UsuarioDto
{
    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string NombreUsuario { get; set; } = string.Empty;

    // es la contraseña normal y en el controlador se convierte en hash
    // si edita puede ir vacia para no cambiarla
    public string? Password { get; set; }

    // mesero, cajero o admin
    [Required]
    [MaxLength(20)]
    public string Rol { get; set; } = string.Empty;
}
