using TamalesDonaTere.Wpf.Infrastructure;
using TamalesDonaTere.Wpf.Models;
using TamalesDonaTere.Wpf.Models.DTOs;

namespace TamalesDonaTere.Wpf.Services;

/// <summary>Los tres reportes que pidió Doña Tere.</summary>
public class ReportesService
{
    private readonly ApiClient _api;

    public ReportesService(ApiClient api)
    {
        _api = api;
    }

    /// <summary>Qué pedidos hay que entregar en una fecha y cuánto hay que cocinar de cada producto.</summary>
    public async Task<PendientesDia> Pendientes(DateTime fecha)
    {
        var dto = await _api.GetAsync<PedidosPendientesDTO>($"api/reportes/pendientes?fecha={fecha:yyyy-MM-dd}");
        return new PendientesDia
        {
            Fecha = dto.Fecha,
            Pedidos = dto.Pedidos.Select(p => p.ToModel()).ToList(),
            Resumen = dto.ResumenProductos.Select(r => r.ToModel()).ToList()
        };
    }

    /// <summary>Qué productos son los más pedidos.</summary>
    public async Task<List<ProductoCantidad>> MasPedidos(int top = 10)
    {
        var lista = await _api.GetAsync<List<ProductoCantidadDTO>>($"api/reportes/productos-mas-pedidos?top={top}");
        return lista.Select(r => r.ToModel()).ToList();
    }

    /// <summary>Cuánto se vendió en el mes.</summary>
    public async Task<ResumenVentas> VentasMes(int anio, int mes)
    {
        var dto = await _api.GetAsync<VentasMesDTO>($"api/reportes/ventas-mes?anio={anio}&mes={mes}");
        return dto.ToModel();
    }
}
