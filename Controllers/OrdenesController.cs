using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MareaApi.Data;
using MareaApi.Models;
using MareaApi.Dtos;

namespace MareaApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrdenesController : ControllerBase
{
    // conexion con la db
    private readonly ApplicationDbContext _dbContext;
    public OrdenesController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // funcion para crear una nueva orden
    // se crea vacia y despues se le agregan los productos
    [HttpPost]
    public async Task<ActionResult> CrearOrden([FromBody] Orden orden)
    {
        // el tipo solo puede ser mesa o llevar
        if (orden.Tipo != "mesa" && orden.Tipo != "llevar")
        {
            return BadRequest("El tipo debe ser mesa o llevar");
        }
        // si es de mesa tiene que traer el numero de mesa
        if (orden.Tipo == "mesa" && (orden.Mesa == null || orden.Mesa <= 0))
        {
            return BadRequest("Falta el número de mesa");
        }
        // una mesa no puede tener dos ordenes abiertas al mismo tiempo
        if (orden.Tipo == "mesa")
        {
            var ordenMesa = await _dbContext.Ordenes.FirstOrDefaultAsync(o => o.Mesa == orden.Mesa && o.Estado == "abierta");
            if (ordenMesa != null)
            {
                return BadRequest("Esa mesa ya tiene una orden abierta");
            }
        }
        // reviso que el usuario que toma la orden exista
        var usuario = await _dbContext.Usuarios.FirstOrDefaultAsync(u => u.Id == orden.UsuarioId && u.Activo == true);
        if (usuario == null)
        {
            return BadRequest("El usuario no existe");
        }
        // se crea la orden solo con los datos necesarios
        Orden nuevaOrden = new Orden();
        nuevaOrden.Tipo = orden.Tipo;
        nuevaOrden.UsuarioId = orden.UsuarioId;
        nuevaOrden.Estado = "abierta";
        nuevaOrden.CreadaEn = DateTime.UtcNow;

        // las de llevar no tienen numero de mesa
        if (orden.Tipo == "mesa")
        {
            nuevaOrden.Mesa = orden.Mesa;
        }
        await _dbContext.Ordenes.AddAsync(nuevaOrden);
        await _dbContext.SaveChangesAsync();
        return Ok(nuevaOrden);
    }

    // funcion para ver las ordenes abiertas con su total
    // es la que se usa en la pantalla de ordenes activas
    [HttpGet("activas")]
    public async Task<ActionResult> ObtenerOrdenesActivas()
    {
        List<Orden> ordenes = await _dbContext.Ordenes
            .Where(o => o.Estado == "abierta")
            .OrderBy(o => o.CreadaEn)
            .ToListAsync();
        // lista donde se guarda cada orden ya con su total
        List<object> resultado = new List<object>();
        foreach (var orden in ordenes)
        {
            // trae los productos de la orden para sacar el total
            List<DetalleOrden> detalles = await _dbContext.DetallesOrden.Where(d => d.OrdenId == orden.Id).ToListAsync();
            decimal total = 0;
            int items = 0;
            foreach (var detalle in detalles)
            {
                total = total + (detalle.PrecioUnitario * detalle.Cantidad);
                items = items + detalle.Cantidad;
            }
            resultado.Add(new
            {
                id = orden.Id,
                tipo = orden.Tipo,
                mesa = orden.Mesa,
                creadaEn = orden.CreadaEn,
                items = items,
                total = total
            });
        }
        return Ok(resultado);
    }

    // funcion para traer una orden con sus productos
    // se usa para editar la orden o para cobrarla
    [HttpGet("{id}")]
    public async Task<ActionResult> ObtenerOrdenPorId([FromRoute] int id)
    {
        var orden = await _dbContext.Ordenes.FirstOrDefaultAsync(o => o.Id == id);
        if (orden == null)
        {
            return NotFound();
        }
        // trae los productos de la orden
        // y con Include hace que tambien venga la info del producto
        List<DetalleOrden> detalles = await _dbContext.DetallesOrden
            .Include(d => d.Producto)
            .Where(d => d.OrdenId == id)
            .ToListAsync();
        // saca el total de la orden
        decimal total = 0;
        foreach (var detalle in detalles)
        {
            total = total + (detalle.PrecioUnitario * detalle.Cantidad);
        }
        return Ok(new
        {
            id = orden.Id,
            tipo = orden.Tipo,
            mesa = orden.Mesa,
            estado = orden.Estado,
            creadaEn = orden.CreadaEn,
            detalles = detalles,
            total = total
        });
    }

    // funcion para agregar un producto a la orden
    // y se recibe el productoId, la cantidad y su nota
    [HttpPost("{id}/productos")]
    public async Task<ActionResult> AgregarProducto([FromRoute] int id, [FromBody] DetalleOrden detalle)
    {
        // se pueden agregar productos solo si la orden esta abierta
        var orden = await _dbContext.Ordenes.FirstOrDefaultAsync(o => o.Id == id && o.Estado == "abierta");
        if (orden == null)
        {
            return BadRequest("La orden no existe o ya no está abierta");
        }
        // revisa que el producto exista
        var producto = await _dbContext.Productos.FirstOrDefaultAsync(p => p.Id == detalle.ProductoId && p.Activo == true);
        if (producto == null)
        {
            return BadRequest("El producto no existe");
        }
        //  y revisa que no se haya acabado
        if (producto.Disponible == false)
        {
            return BadRequest("El producto no está disponible por hoy");
        }
        // si no mandan cantidad se agrega 1
        if (detalle.Cantidad <= 0)
        {
            detalle.Cantidad = 1;
        }
        // si la nota viene vacia se guarda como null
        if (detalle.Notas == "")
        {
            detalle.Notas = null;
        }
        // si el producto ya esta en la orden con la misma nota solo suma la cantidad
        var detalleExistente = await _dbContext.DetallesOrden.FirstOrDefaultAsync(d => d.OrdenId == id && d.ProductoId == detalle.ProductoId && d.Notas == detalle.Notas);
        if (detalleExistente != null)
        {
            detalleExistente.Cantidad = detalleExistente.Cantidad + detalle.Cantidad;
            await _dbContext.SaveChangesAsync();
            return Ok(detalleExistente);
        }
        // sino se agrega como una linea nueva en la orden
        // el precio se copia del producto para que no cambie si despues sube
        DetalleOrden nuevoDetalle = new DetalleOrden();
        nuevoDetalle.OrdenId = id;
        nuevoDetalle.ProductoId = detalle.ProductoId;
        nuevoDetalle.Cantidad = detalle.Cantidad;
        nuevoDetalle.Notas = detalle.Notas;
        nuevoDetalle.PrecioUnitario = producto.Precio;
        await _dbContext.DetallesOrden.AddAsync(nuevoDetalle);
        await _dbContext.SaveChangesAsync();
        return Ok(nuevoDetalle);
    }

    // funcion para cambiar la cantidad o la nota de un producto de la orden
    // se usa con los botones + y - 
    [HttpPut("{id}/productos/{detalleId}")]
    public async Task<ActionResult> CambiarProducto([FromRoute] int id, [FromRoute] int detalleId, [FromBody] DetalleOrden datos)
    {
        var orden = await _dbContext.Ordenes.FirstOrDefaultAsync(o => o.Id == id && o.Estado == "abierta");
        if (orden == null)
        {
            return BadRequest("La orden no existe o ya no está abierta");
        }
        var detalle = await _dbContext.DetallesOrden.FirstOrDefaultAsync(d => d.Id == detalleId && d.OrdenId == id);
        if (detalle == null)
        {
            return NotFound();
        }
        // si la cantidad llega a 0 quita el producto de la orden
        if (datos.Cantidad <= 0)
        {
            _dbContext.DetallesOrden.Remove(detalle);
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }
        detalle.Cantidad = datos.Cantidad;
        detalle.Notas = datos.Notas;
        await _dbContext.SaveChangesAsync();
        return Ok(detalle);
    }

    // funcion para quitar un producto de la orden
    [HttpDelete("{id}/productos/{detalleId}")]
    public async Task<ActionResult> QuitarProducto([FromRoute] int id, [FromRoute] int detalleId)
    {
        var orden = await _dbContext.Ordenes.FirstOrDefaultAsync(o => o.Id == id && o.Estado == "abierta");
        if (orden == null)
        {
            return BadRequest("La orden no existe o ya no está abierta");
        }

        var detalle = await _dbContext.DetallesOrden.FirstOrDefaultAsync(d => d.Id == detalleId && d.OrdenId == id);
        if (detalle == null)
        {
            return NotFound();
        }
        _dbContext.DetallesOrden.Remove(detalle);
        await _dbContext.SaveChangesAsync();
        return NoContent();
    }

    // funcion para eliminar una orden que todavia no se cobra
    // esta si se borra de la db porque todavia no tiene pago
    // y sus productos se borran solos por el borrado en cascada
    [HttpDelete("{id}")]
    public async Task<ActionResult> EliminarOrden([FromRoute] int id)
    {
        var orden = await _dbContext.Ordenes.FirstOrDefaultAsync(o => o.Id == id);
        if (orden == null)
        {
            return NotFound();
        }
        // las ordenes cobradas no se borran y solo las cancela el admin
        if (orden.Estado != "abierta")
        {
            return BadRequest("Solo se pueden eliminar órdenes que no se han cobrado");
        }
        _dbContext.Ordenes.Remove(orden);
        await _dbContext.SaveChangesAsync();
        return NoContent();
    }

    // funcion para cobrar una orden
    // se recibe el metodo de pago de efectivo o tarjeta y si es efectivo con cuanto pago el cliente
    [HttpPost("{id}/cobrar")]
    public async Task<ActionResult> CobrarOrden([FromRoute] int id, [FromBody] Pago datosPago)
    {
        // hace que solo se puedan cobrar ordenes abiertas
        var orden = await _dbContext.Ordenes.FirstOrDefaultAsync(o => o.Id == id && o.Estado == "abierta");
        if (orden == null)
        {
            return BadRequest("La orden no existe o ya fue cobrada");
        }
        // no se puede cobrar si la caja no esta abierta
        var caja = await _dbContext.Cajas.FirstOrDefaultAsync(c => c.Estado == "abierta");
        if (caja == null)
        {
            return BadRequest("No hay caja abierta primero abre la caja");
        }
        //solo puede ser efectivo o tarjeta
        if (datosPago.Metodo != "efectivo" && datosPago.Metodo != "tarjeta")
        {
            return BadRequest("El método debe ser efectivo o tarjeta");
        }
        // trae los productos de la orden
        List<DetalleOrden> detalles = await _dbContext.DetallesOrden.Where(d => d.OrdenId == id).ToListAsync();
        if (detalles.Count == 0)
        {
            return BadRequest("La orden no tiene productos");
        }
        // saca el subtotal
        decimal subtotal = 0;
        foreach (var detalle in detalles)
        {
            subtotal = subtotal + (detalle.PrecioUnitario * detalle.Cantidad);
        }
        // se arma el pago
        Pago pago = new Pago();
        pago.OrdenId = id;
        pago.CajaId = caja.Id;
        pago.Metodo = datosPago.Metodo;
        pago.Subtotal = subtotal;
        pago.CobradoEn = DateTime.UtcNow;

        if (datosPago.Metodo == "efectivo")
        {
            // en efectivo no hay recargo pero hay que revisar que alcance el dinero
            if (datosPago.MontoRecibido == null || datosPago.MontoRecibido < subtotal)
            {
                return BadRequest("El monto recibido no alcanza para pagar la orden");
            }
            pago.Recargo = 0;
            pago.Total = subtotal;
            pago.MontoRecibido = datosPago.MontoRecibido;
            pago.Cambio = datosPago.MontoRecibido - subtotal;
        }
        else
        {
            // con tarjeta se suma el 3% de comision de la terminal
            pago.Recargo = Math.Round(subtotal * 0.03m, 2);
            pago.Total = subtotal + pago.Recargo;
        }
        // la orden pasa a cobrada
        orden.Estado = "cobrada";
        await _dbContext.Pagos.AddAsync(pago);
        await _dbContext.SaveChangesAsync();
        return Ok(pago);
    }

    // funcion para cancelar una orden que ya se cobro
    // solo el admin puede y solo mientras la caja de ese turno siga abierta
    [HttpPut("{id}/cancelar")]
    public async Task<ActionResult> CancelarOrden([FromRoute] int id, [FromBody] CancelacionDto cancelacion)
    {
        var orden = await _dbContext.Ordenes.FirstOrDefaultAsync(o => o.Id == id && o.Estado == "cobrada");
        if (orden == null)
        {
            return BadRequest("La orden no existe o no está cobrada");
        }
        // revisa que quien cancela sea admin
        var usuario = await _dbContext.Usuarios.FirstOrDefaultAsync(u => u.Id == cancelacion.UsuarioId && u.Activo == true);
        if (usuario == null || usuario.Rol != "admin")
        {
            return BadRequest("Solo el admin puede cancelar órdenes");
        }
        // busca el pago de la orden
        var pago = await _dbContext.Pagos.FirstOrDefaultAsync(p => p.OrdenId == id);
        if (pago == null)
        {
            return BadRequest("No se encontró el pago de la orden");
        }
        // revisa que la caja donde se cobro siga abierta
        var caja = await _dbContext.Cajas.FirstOrDefaultAsync(c => c.Id == pago.CajaId);
        if (caja == null || caja.Estado != "abierta")
        {
            return BadRequest("No se puede cancelar porque ya se hizo el corte de esa caja");
        }
        // se marca como cancelada
        // el pago se queda guardado pero ya no cuenta en el corte
        orden.Estado = "cancelada";
        orden.MotivoCancelacion = cancelacion.Motivo;
        orden.CanceladaPorId = cancelacion.UsuarioId;
        orden.CanceladaEn = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync();
        return Ok(orden);
    }
}
