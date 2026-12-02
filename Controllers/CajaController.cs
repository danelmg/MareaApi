using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MareaApi.Data;
using MareaApi.Models;

namespace MareaApi.Controllers;
[Route("api/[controller]")]
[ApiController]
public class CajaController : ControllerBase
{
    // conexion con la db
    private readonly ApplicationDbContext _dbContext;
    public CajaController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // funcion para abrir la caja con el dinero inicial
    [HttpPost("abrir")]
    public async Task<ActionResult> AbrirCaja([FromBody] Caja caja)
    {
        // solo puede haber una caja abierta a la vez
        var cajaAbierta = await _dbContext.Cajas.FirstOrDefaultAsync(c => c.Estado == "abierta");
        if (cajaAbierta != null)
        {
            return BadRequest("Ya hay una caja abierta primero cierrala");
        }
        // revisar que el cajero exista
        var cajero = await _dbContext.Usuarios.FirstOrDefaultAsync(u => u.Id == caja.CajeroId && u.Activo == true);
        if (cajero == null)
        {
            return BadRequest("El cajero no existe");
        }
        // solo el cajero o el admin pueden abrir la caja
        if (cajero.Rol != "cajero" && cajero.Rol != "admin")
        {
            return BadRequest("Solo un cajero o el admin pueden abrir la caja");
        }
        // el fonde del inicio no puede ser negativo
        if (caja.FondoInicial < 0)
        {
            return BadRequest("El dinero inicial no puede ser negativo");
        }
        // se crea la caja nueva solo con los datos necesarios
        Caja nuevaCaja = new Caja();
        nuevaCaja.CajeroId = caja.CajeroId;
        nuevaCaja.FondoInicial = caja.FondoInicial;
        nuevaCaja.Estado = "abierta";
        nuevaCaja.AbiertaEn = DateTime.UtcNow;
        await _dbContext.Cajas.AddAsync(nuevaCaja);
        await _dbContext.SaveChangesAsync();
        return Ok(nuevaCaja);
    }

    // funcion para traer la caja que esta abierta ahorita
    [HttpGet("abierta")]
    public async Task<ActionResult> ObtenerCajaAbierta()
    {
        var caja = await _dbContext.Cajas.FirstOrDefaultAsync(c => c.Estado == "abierta");
        if (caja == null)
        {
            return NotFound("No hay ninguna caja abierta");
        }
        return Ok(caja);
    }

    // funcion para registrar un retiro de efectivo
    [HttpPost("{id}/retiros")]
    public async Task<ActionResult> RegistrarRetiro([FromRoute] int id, [FromBody] Retiro retiro)
    {
        // el retiro solo se puede hacer si la caja esta abierta
        var caja = await _dbContext.Cajas.FirstOrDefaultAsync(c => c.Id == id && c.Estado == "abierta");
        if (caja == null)
        {
            return BadRequest("La caja no existe o ya está cerrada");
        }
        // el monto tiene que ser mayor a 0
        if (retiro.Monto <= 0)
        {
            return BadRequest("El monto del retiro debe ser mayor a 0");
        }
        // se crea el retiro y se liga a la caja
        Retiro nuevoRetiro = new Retiro();
        nuevoRetiro.CajaId = id;
        nuevoRetiro.Concepto = retiro.Concepto;
        nuevoRetiro.Monto = retiro.Monto;
        nuevoRetiro.CreadoEn = DateTime.UtcNow;

        await _dbContext.Retiros.AddAsync(nuevoRetiro);
        await _dbContext.SaveChangesAsync();
        return Ok(nuevoRetiro);
    }

    // funcion para ver los retiros de la caja del mas nuevo al mas viejo
    [HttpGet("{id}/retiros")]
    public async Task<ActionResult> ObtenerRetiros([FromRoute] int id)
    {
        List<Retiro> retiros = await _dbContext.Retiros
            .Where(r => r.CajaId == id)
            .OrderByDescending(r => r.CreadoEn)
            .ToListAsync();
        return Ok(retiros);
    }

    // funcion para ver las ordenes cobradas de la caja
    // se usa para que el admin pueda cancelar una orden que se cobro mal
    [HttpGet("{id}/cobradas")]
    public async Task<ActionResult> ObtenerOrdenesCobradas([FromRoute] int id)
    {
        // trae los pagos de esta caja del mas nuevo al mas viejo
        List<Pago> pagos = await _dbContext.Pagos
            .Where(p => p.CajaId == id)
            .OrderByDescending(p => p.CobradoEn)
            .ToListAsync();
        // lista donde se guarda cada orden con los datos de su pago
        List<object> resultado = new List<object>();
        foreach (var pago in pagos)
        {
            // solo se agregan las ordenes cobradas, las canceladas ya no
            var orden = await _dbContext.Ordenes.FirstOrDefaultAsync(o => o.Id == pago.OrdenId);
            if (orden != null && orden.Estado == "cobrada")
            {
                resultado.Add(new
                {
                    id = orden.Id,
                    tipo = orden.Tipo,
                    mesa = orden.Mesa,
                    metodo = pago.Metodo,
                    total = pago.Total,
                    cobradoEn = pago.CobradoEn
                });
            }
        }
        return Ok(resultado);
    }

    // funcion para cerrar la caja y hacer el corte
    [HttpPost("{id}/cerrar")]
    public async Task<ActionResult> CerrarCaja([FromRoute] int id, [FromBody] Caja datosCierre)
    {
        // solo se puede cerrar si esta abierta
        var caja = await _dbContext.Cajas.FirstOrDefaultAsync(c => c.Id == id && c.Estado == "abierta");
        if (caja == null)
        {
            return BadRequest("La caja no existe o ya está cerrada");
        }
        // el cajero tiene que capturar lo que conto
        if (datosCierre.EfectivoContado == null || datosCierre.EfectivoContado < 0)
        {
            return BadRequest("Hay que capturar el efectivo contado");
        }
        decimal efectivoContado = datosCierre.EfectivoContado.Value;
        // variables para ir sumando los pagos
        decimal ventasEfectivo = 0;
        decimal ventasTarjeta = 0;
        decimal recargosTarjeta = 0;
        decimal totalTarjeta = 0;

        // suma los pagos de esta caja
        // solo cuentan los de ordenes cobradas las canceladas no
        List<Pago> pagos = await _dbContext.Pagos.Where(p => p.CajaId == id).ToListAsync();
        foreach (var pago in pagos)
        {
            var orden = await _dbContext.Ordenes.FirstOrDefaultAsync(o => o.Id == pago.OrdenId);
            if (orden != null && orden.Estado == "cobrada")
            {
                if (pago.Metodo == "efectivo")
                {
                    ventasEfectivo = ventasEfectivo + pago.Total;
                }
                else
                {
                    ventasTarjeta = ventasTarjeta + pago.Subtotal;
                    recargosTarjeta = recargosTarjeta + pago.Recargo;
                    totalTarjeta = totalTarjeta + pago.Total;
                }
            }
        }
        // suma los retiros de esta caja
        decimal totalRetiros = 0;
        List<Retiro> retiros = await _dbContext.Retiros.Where(r => r.CajaId == id).ToListAsync();
        foreach (var retiro in retiros)
        {
            totalRetiros = totalRetiros + retiro.Monto;
        }
        // lo que deberia haber = fondo + ventas en efectivo - retiros
        decimal efectivoEsperado = caja.FondoInicial + ventasEfectivo - totalRetiros;

        // si sale negativo falta dinero, si sale positivo sobra
        decimal diferencia = efectivoContado - efectivoEsperado;

        // ventas totales del turno = efectivo + tarjeta (sin el recargo)
        decimal ventasTotales = ventasEfectivo + ventasTarjeta;

        // se guardan los datos del corte y se cierra la caja
        caja.EfectivoContado = efectivoContado;
        caja.EfectivoEsperado = efectivoEsperado;
        caja.Diferencia = diferencia;
        caja.Estado = "cerrada";
        caja.CerradaEn = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();
        // se regresa el resumen del corte para mostrarlo en la pantalla
        return Ok(new
        {
            fondoInicial = caja.FondoInicial,
            ventasEfectivo = ventasEfectivo,
            totalRetiros = totalRetiros,
            efectivoEsperado = efectivoEsperado,
            efectivoContado = efectivoContado,
            diferencia = diferencia,
            ventasTarjeta = ventasTarjeta,
            recargosTarjeta = recargosTarjeta,
            totalTarjeta = totalTarjeta,
            ventasTotales = ventasTotales
        });
    }

    // funcion para ver el historial de cortes
    [HttpGet]
    public async Task<ActionResult> ObtenerCortes()
    {
        List<Caja> cajas = await _dbContext.Cajas
            .Where(c => c.Estado == "cerrada")
            .OrderByDescending(c => c.CerradaEn)
            .ToListAsync();
        return Ok(cajas);
    }
}
