using PedidosDonaTere.Api.Entities;
using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Api.Mappers;

public static class PedidoMapper
{
    public static DetallePedidoDTO ToDTO(this DetallesPedido detalle)
    {
        var dto = new DetallePedidoDTO
        {
            ProductoId = detalle.ProductoId,
            ProductoNombre = detalle.Producto?.Nombre ?? string.Empty,
            Cantidad = detalle.Cantidad,
            PrecioUnitario = detalle.PrecioUnitario
        };
        return dto;
    }

    public static PedidoDTO ToDTO(this Pedidos pedido)
    {
        var dto = new PedidoDTO
        {
            Id = pedido.Id,
            ClienteId = pedido.ClienteId,
            ClienteNombre = pedido.Cliente?.Nombre ?? string.Empty,
            ClienteTelefono = pedido.Cliente?.Telefono ?? string.Empty,
            FechaRegistro = pedido.FechaRegistro,
            FechaEntrega = pedido.FechaEntrega,
            Pagado = pedido.Pagado,
            Estado = pedido.Estado,
            Total = pedido.Total,
            Detalles = pedido.Detalles.Select(d => d.ToDTO()).ToList()
        };
        return dto;
    }
}
