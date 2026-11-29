using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MareaApi.Data;
using MareaApi.Models;

namespace MareaApi.Controllers;
// Creamos el controlador del catálogo de productos del menú
[Route("api/[controller]")]
[ApiController]
public class ProductosController : ControllerBase
{private readonly ApplicationDbContext _dbContext;

    // Creamos el constructor para la conexion a la bd
    public ProductosController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Creamos una función para crear un nuevo producto
    [HttpPost]
    public async Task<ActionResult> CrearProducto([FromBody] Producto producto)
    {
        // con await esperamos a que se guarde antes de responder
        await _dbContext.Productos.AddAsync(producto);
        await _dbContext.SaveChangesAsync();
        return Ok(producto);
    }

    // Creamos una funcion para obtener todos los productos que están activos
    [HttpGet]
    public async Task<ActionResult> ObtenerProductos()
    {
        List<Producto> productos = await _dbContext.Productos
            .Where(p => p.Activo)
            .ToListAsync();
        return Ok(productos);
    }

    // Buscamos un producto por su id
    [HttpGet("{id}")]
    public async Task<ActionResult> ObtenerProductoPorId([FromRoute] int id)
    {
        var producto = await _dbContext.Productos.FirstOrDefaultAsync(p => p.Id == id && p.Activo);
        if (producto == null)
            return NotFound();
        return Ok(producto);
    }

    // Editamos un producto solo se puede si esta activo
    [HttpPut("{id}")]
    public async Task<ActionResult> ActualizarProducto([FromRoute] int id, [FromBody] Producto productoActualizado)
    {
        var producto = await _dbContext.Productos.FirstOrDefaultAsync(p => p.Id == id && p.Activo);
        if (producto == null)
            return NotFound();
        //Pasamos los datos nuevos al producto que se va a actualizar
        producto.Nombre = productoActualizado.Nombre;
        producto.Categoria = productoActualizado.Categoria;
        producto.Precio = productoActualizado.Precio;
        producto.Disponible = productoActualizado.Disponible;
        producto.ImagenUrl = productoActualizado.ImagenUrl;

        await _dbContext.SaveChangesAsync();
        return Ok(producto);
    }

    // Creamos una funcion para eliminar un producto, pero no se borra de la bd solo se pone Activo en false
    // porque si se borra se pierden las ventasa donde aparece.
    [HttpDelete("{id}")]
    public async Task<ActionResult> EliminarProducto([FromRoute] int id)
    {
        var producto = await _dbContext.Productos.FirstOrDefaultAsync(p => p.Id == id && p.Activo);
        if (producto == null)
            return NotFound();

        producto.Activo = false;
        await _dbContext.SaveChangesAsync();
        return NoContent();
    }
}
