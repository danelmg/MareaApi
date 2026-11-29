using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace MareaApi.Models;

// Cada registro es una apertura de caja (un turno), no la caja física
public class Caja
{
    public int Id { get; set; }

    // Cajero que abrió la caja
    public int CajeroId { get; set; }
    public Usuario? Cajero { get; set; }

    [Precision(10, 2)]
    public decimal FondoInicial { get; set; }

    // "abierta" o "cerrada"
    [Required]
    [MaxLength(10)]
    public string Estado { get; set; } = "abierta";

    public DateTime AbiertaEn { get; set; } = DateTime.UtcNow;

    // Estos campos se llenan al cerrar la caja (corte)
    public DateTime? CerradaEn { get; set; }
    [Precision(10, 2)]
    public decimal? EfectivoContado { get; set; }
    [Precision(10, 2)]
    public decimal? EfectivoEsperado { get; set; }
    [Precision(10, 2)]
    public decimal? Diferencia { get; set; }

    public ICollection<Pago> Pagos { get; set; } = new List<Pago>();
    public ICollection<Retiro> Retiros { get; set; } = new List<Retiro>();
}
