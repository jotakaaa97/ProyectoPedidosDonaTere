using Microsoft.EntityFrameworkCore;
using PedidosDonaTere.Api.Entities;
using PedidosDonaTere.Api.Mappers;
using PedidosDonaTere.Api.Repositories;
using PedidosDonaTere.Core;
using PedidosDonaTere.Core.DTOs;
using PedidosDonaTere.Api.Common;

namespace PedidosDonaTere.Api.Services;

public class PedidoService
{
    public Repository<Pedidos> Repository;
    public Repository<Productos> ProductosRepository;

    public PedidoService(Repository<Pedidos> repository, Repository<Productos> productosRepository)
    {
        Repository = repository;
        ProductosRepository = productosRepository;
    }

    public List<PedidoDTO> GetAll(DateTime? fechaEntrega, string? estado, bool? pagado, int? clienteId)
    {
        var query = ConDetalle();

        if (fechaEntrega.HasValue)
        {
            var dia = fechaEntrega.Value.Date;
            query = query.Where(x => x.FechaEntrega == dia);
        }

        if (!string.IsNullOrWhiteSpace(estado))
        {
            var filtro = estado.Trim();
            query = query.Where(x => x.Estado == filtro);
        }

        if (pagado.HasValue)
        {
            query = query.Where(x => x.Pagado == pagado.Value);
        }

        if (clienteId.HasValue)
        {
            query = query.Where(x => x.ClienteId == clienteId.Value);
        }

        var todos = query.OrderBy(x => x.FechaEntrega).ThenBy(x => x.Id).ToList()
            .Select(x => x.ToDTO()).ToList();
        return todos;
    }

    public PedidoDTO? GetById(int id)
    {
        var data = ConDetalle().FirstOrDefault(x => x.Id == id);
        if (data == null) return null;
        return data.ToDTO();
    }

    // El cliente solo manda producto y cantidad  y los precios y el total los calcula el server
    // Las reglas (fecha, productos disponibles) ya las validó NewPedidoValidatoot
    public PedidoDTO? Create(CreatePedidoDTO dto)
    {
        var ids = dto.Detalles.Select(d => d.ProductoId).Distinct().ToList();
        var productos = ProductosRepository.Query().Where(p => ids.Contains(p.Id)).ToList();

        var pedido = new Pedidos
        {
            ClienteId = dto.ClienteId,
            FechaRegistro = DateTime.Now,
            FechaEntrega = dto.FechaEntrega.Date,
            Pagado = dto.Pagado,
            Estado = EstadoPedido.Pendiente
        };

        foreach (var detalle in dto.Detalles)
        {
            var producto = productos.First(p => p.Id == detalle.ProductoId);
            pedido.Detalles.Add(new DetallesPedido
            {
                ProductoId = producto.Id,
                Cantidad = detalle.Cantidad,
                PrecioUnitario = producto.Precio   // para q se congeoe el precio del dia de hoy
            });
        }

        pedido.Total = pedido.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario);

        var data = Repository.Add(pedido);   
        return GetById(data.Id);
    }

    public PedidoDTO? CambiarPago(CambiarPagoDTO dto)
    {
        var data = ConDetalle().FirstOrDefault(x => x.Id == dto.Id);
        if (data != null)
        {
            data.Pagado = dto.Pagado;
            Repository.Update(data);
            return data.ToDTO();
        }
        return null;
    }

    // Pasa un pedido a entregado o cancelado 
    public PedidoDTO? CambiarEstado(CambiarEstadoDTO dto)
    {
        var data = ConDetalle().FirstOrDefault(x => x.Id == dto.Id);
        if (data != null)
        {
            data.Estado = EstadoPedido.Todos.First(e =>
                e.Equals(dto.Estado.Trim(), StringComparison.OrdinalIgnoreCase));
            Repository.Update(data);
            return data.ToDTO();
        }
        return null;
    }

    private IQueryable<Pedidos> ConDetalle()
    {
        return Repository.Query()
            .Include(x => x.Cliente)
            .Include(x => x.Detalles)
                .ThenInclude(d => d.Producto);
    }
}
