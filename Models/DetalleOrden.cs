using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
namespace MareaApi.Models;


public class DetalleOrden
{
    public int Id { get; set; }

    public int OrdenId { get; set; }
    [JsonIgnore]
    public Orden? Orden { get; set; }

    public int ProductoId { get; set; }
    public Producto? Producto { get; set; }

    public int Cantidad { get; set; }

    // notas del producto, por ejemplo: pozole rojo, milanesa de res, coca zero, etc.
    [MaxLength(100)]
    public string? Notas { get; set; }

    // Precio copiado del producto al momento de agregarlo 
    [Precision(10, 2)]
    public decimal PrecioUnitario { get; set; }

    
}
