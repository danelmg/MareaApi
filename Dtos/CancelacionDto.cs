using System.ComponentModel.DataAnnotations;

namespace MareaApi.Dtos;

// clase para recibir los datos de la cancelacion de una orden
public class CancelacionDto
{
    // usuario que cancela (tiene que ser admin)
    public int UsuarioId { get; set; }

    // por que se cancela la orden
    [Required]
    [MaxLength(250)]
    public string Motivo { get; set; } = string.Empty;
}
