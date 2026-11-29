using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace MareaApi.Models;

public class Pago
{
    public int Id { get; set; }

    // Una orden tiene como máximo un pago
    public int OrdenId { get; set; }
    [JsonIgnore]
    public Orden? Orden { get; set; }

    // Caja (turno) en la que se cobró: obligatoria, no se cobra sin caja abierta
    public int CajaId { get; set; }
    [JsonIgnore]
    public Caja? Caja { get; set; }

    // efectivo o tarjeta
    [Required]
    [MaxLength(10)]
    public string Metodo { get; set; } = string.Empty;

    // La venta (suma de los productos)
    [Precision(10, 2)]
    public decimal Subtotal { get; set; }

    // 3 % si es con tarjeta, 0 si es en efectivo
    [Precision(10, 2)]
    public decimal Recargo { get; set; }

    // Subtotal + Recargo: lo que se cobra
    [Precision(10, 2)]
    public decimal Total { get; set; }

    // Solo para efectivo
    [Precision(10, 2)]
    public decimal? MontoRecibido { get; set; }
    [Precision(10, 2)]
    public decimal? Cambio { get; set; }

    public DateTime CobradoEn { get; set; } = DateTime.UtcNow;
}
