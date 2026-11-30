using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MareaApi.Data;
using MareaApi.Models;

namespace MareaApi.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ReportesController : ControllerBase
{
    // conexion con la db
    private readonly ApplicationDbContext _dbContext;

    public ReportesController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // funcion para sacar el reporte 
    // el periodo puede ser: dia, semana, mes o año
    [HttpGet]
    public async Task<ActionResult> ObtenerReporte([FromQuery] string periodo)
    {
        // en la db las fechas estan en hora utc
        // mexico esta 6 horas atras, asi que restamos para tener la hora de aqui
        DateTime ahoraMexico = DateTime.UtcNow.AddHours(-6);
        // fecha desde donde empieza el reporte 
        DateTime inicio;
        if (periodo == "dia")
        {
         // desde hoy a las 00:00
            inicio = ahoraMexico.Date;
        }
        else if (periodo == "semana")
        {
            // los ultimos 7 dias contando hoy
            inicio = ahoraMexico.Date.AddDays(-6);
        }
        else if (periodo == "mes")
        {
            // desde el dia 1 del mes
            inicio = new DateTime(ahoraMexico.Year, ahoraMexico.Month, 1);
        }
        else if (periodo == "anio")
        {
            // desde el 1 de enero
            inicio = new DateTime(ahoraMexico.Year, 1, 1);
        }
        else
        {
            return BadRequest("El periodo debe ser dia, semana, mes o anio");
        }
        // se regresa la fecha a utc para compararla con la db
        DateTime inicioUtc = inicio.AddHours(6);

        // variables que van sumando
        decimal ventasEfectivo = 0;
        decimal ventasTarjeta = 0;
        decimal recargosTarjeta = 0;
        decimal totalCobradoTarjeta = 0;
        int numeroOrdenes = 0;
        // traer los pagos del periodo junto con su orden
        List<Pago> pagos = await _dbContext.Pagos
            .Include(p => p.Orden)
            .Where(p => p.CobradoEn >= inicioUtc)
            .ToListAsync();

        foreach (var pago in pagos)
        {
            // solo cuentan las ordenes cobradas las canceladas no
            if (pago.Orden != null && pago.Orden.Estado == "cobrada")
            {
                numeroOrdenes = numeroOrdenes + 1;
                if (pago.Metodo == "efectivo")
                {
                    ventasEfectivo = ventasEfectivo + pago.Subtotal;
                }
                else
                {
                    ventasTarjeta = ventasTarjeta + pago.Subtotal;
                    recargosTarjeta = recargosTarjeta + pago.Recargo;
                    totalCobradoTarjeta = totalCobradoTarjeta + pago.Total;
                }
            }
        }

        // sumar los retiros del periodo
        decimal totalRetiros = 0;
        List<Retiro> retiros = await _dbContext.Retiros.Where(r => r.CreadoEn >= inicioUtc).ToListAsync();
        foreach (var retiro in retiros)
        {
            totalRetiros = totalRetiros + retiro.Monto;
        }
        // total vendido = efectivo + tarjeta ,sin el recargo porque ese es para el banco
        decimal totalVendido = ventasEfectivo + ventasTarjeta;
        // ganancia aproximada = lo vendido - los gastos de la caja
        decimal gananciaAproximada = totalVendido - totalRetiros;

        return Ok(new
        {
            periodo = periodo,
            desde = inicio,
            numeroOrdenes = numeroOrdenes,
            totalVendido = totalVendido,
            ventasEfectivo = ventasEfectivo,
            ventasTarjeta = ventasTarjeta,
            recargosTarjeta = recargosTarjeta,
            totalCobradoTarjeta = totalCobradoTarjeta,
            totalRetiros = totalRetiros,
            gananciaAproximada = gananciaAproximada
        });
    }
}
