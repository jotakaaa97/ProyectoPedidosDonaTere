using TamalesDonaTere.Wpf.Infrastructure;
using TamalesDonaTere.Wpf.Models;
using TamalesDonaTere.Wpf.Models.DTOs;

namespace TamalesDonaTere.Wpf.Services;

public class PedidosService
{
    private readonly ApiClient _api;

    public PedidosService(ApiClient api)
    {
        _api = api;
    }

    public async Task<List<Pedido>> GetAll(DateTime? fechaEntrega = null, string? estado = null, bool? pagado = null)
    {
        var filtros = new List<string>();
        if (fechaEntrega.HasValue) filtros.Add($"fechaEntrega={fechaEntrega.Value:yyyy-MM-dd}");
        if (!string.IsNullOrWhiteSpace(estado)) filtros.Add($"estado={Uri.EscapeDataString(estado)}");
        if (pagado.HasValue) filtros.Add($"pagado={pagado.Value.ToString().ToLower()}");

        var url = "api/pedidos" + (filtros.Count == 0 ? "" : "?" + string.Join("&", filtros));
        var lista = await _api.GetAsync<List<PedidoDTO>>(url);
        return lista.Select(p => p.ToModel()).ToList();
    }

    /// <summary>Solo se manda producto y cantidad: los precios y el total los calcula la API.</summary>
    public async Task<Pedido> Create(int clienteId, DateTime fechaEntrega, bool pagado, IEnumerable<LineaPedido> lineas)
    {
        var dto = new CreatePedidoDTO
        {
            ClienteId = clienteId,
            FechaEntrega = fechaEntrega.Date,
            Pagado = pagado,
            Detalles = lineas
                .Select(l => new CreateDetalleDTO { ProductoId = l.ProductoId, Cantidad = l.Cantidad })
                .ToList()
        };

        var creado = await _api.PostAsync<PedidoDTO>("api/pedidos", dto);
        return creado.ToModel();
    }

    public async Task<Pedido> CambiarPago(int id, bool pagado)
    {
        var dto = await _api.PutAsync<PedidoDTO>($"api/pedidos/{id}/pago",
            new CambiarPagoDTO { Id = id, Pagado = pagado });
        return dto.ToModel();
    }

    public async Task<Pedido> CambiarEstado(int id, string estado)
    {
        var dto = await _api.PutAsync<PedidoDTO>($"api/pedidos/{id}/estado",
            new CambiarEstadoDTO { Id = id, Estado = estado });
        return dto.ToModel();
    }
}
