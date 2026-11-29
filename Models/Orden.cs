using System.ComponentModel.DataAnnotations;

namespace MareaApi.Models;

public class Orden
{
    public int Id { get; set; }

    // "mesa" o "llevar"
    [Required]
    [MaxLength(10)]
    public string Tipo { get; set; } = string.Empty;

    // Solo se llena cuando Tipo = "mesa"
    public int? Mesa { get; set; }

    // "abierta", "cobrada" o "cancelada"
    [Required]
    [MaxLength(15)]
    public string Estado { get; set; } = "abierta";

    public DateTime CreadaEn { get; set; } = DateTime.UtcNow;

    // Quién capturó la orden
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    // Datos de la cancelación (solo admin)
    [MaxLength(250)]
    public string? MotivoCancelacion { get; set; }
    public int? CanceladaPorId { get; set; }
    public Usuario? CanceladaPor { get; set; }
    public DateTime? CanceladaEn { get; set; }

    // Productos de la orden
    public ICollection<DetalleOrden> Detalles { get; set; } = new List<DetalleOrden>();

    // Queda en null mientras la orden no se cobre
    public Pago? Pago { get; set; }
}
