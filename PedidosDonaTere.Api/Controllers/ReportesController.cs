using Microsoft.AspNetCore.Mvc;
using PedidosDonaTere.Api.Services;

namespace PedidosDonaTere.Api.Controllers;

[ApiController]
[Route("api/reportes")]
public class ReportesController : ControllerBase
{
    public ReporteService Service { get; }

    public ReportesController(ReporteService service)
    {
        Service = service;
    }

    // Q hay que entregar  en una fecha y si no se indica se usa mañana
    [HttpGet("pendientes")]
    public IActionResult Pendientes(DateTime? fecha)
    {
        var dia = fecha ?? DateTime.Today.AddDays(1);
        var data = Service.PendientesPorFecha(dia);
        return Ok(data);
    }

    [HttpGet("productos-mas-pedidos")]
    public IActionResult ProductosMasPedidos(int top = 10)
    {
        if (top < 1 || top > 100)
            return BadRequest(new List<string> { "El parámetro 'top' debe estar entre 1 y 100" });

        var data = Service.ProductosMasPedidos(top);
        return Ok(data);
    }

    // Ventas del mes y si no se indican año y mes se usa el mes actual
    [HttpGet("ventas-mes")]
    public IActionResult VentasMes(int? anio, int? mes)
    {
        var hoy = DateTime.Today;
        var a = anio ?? hoy.Year;
        var m = mes ?? hoy.Month;

        if (m < 1 || m > 12)
            return BadRequest(new List<string> { "El mes debe estar entre 1 y 12" });
        if (a < 2000 || a > 2100)
            return BadRequest(new List<string> { "El año no es válido" });

        var data = Service.VentasDelMes(a, m);
        return Ok(data);
    }
}
