using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace MareaApi.Models;

public class Retiro
{
    public int Id { get; set; }

    public int CajaId { get; set; }
    [JsonIgnore]
    public Caja? Caja { get; set; }

    // Ejemplo: Hielo, Bolillo
    [Required]
    [MaxLength(150)]
    public string Concepto { get; set; } = string.Empty;

    [Precision(10, 2)]
    public decimal Monto { get; set; }

    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
}
