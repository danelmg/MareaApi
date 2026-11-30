using System.ComponentModel.DataAnnotations;

namespace MareaApi.Dtos;

//recibe el usuario y la contraseña del login
public class LoginDto
{
    [Required]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
