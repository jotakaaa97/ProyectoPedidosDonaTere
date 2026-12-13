using Microsoft.EntityFrameworkCore;
using PedidosDonaTere.Api.Entities;
using PedidosDonaTere.Api.Mappers;
using PedidosDonaTere.Api.Repositories;
using PedidosDonaTere.Core;
using PedidosDonaTere.Core.DTOs;
using PedidosDonaTere.Api.Common;

namespace PedidosDonaTere.Api.Services;

public class ReporteService
{
    public Repository<Pedidos> Repository;
    public Repository<DetallesPedido> DetallesRepository;

    public ReporteService(Repository<Pedidos> repository, Repository<DetallesPedido> detallesRepository)
    {
        Repository = repository;
        DetallesRepository = detallesRepository;
    }

    // reporte de pedidos pendientes de entregar en una fecha y  resumen de lo que hay que cocinar
    public PedidosPendientesDTO PendientesPorFecha(DateTime fecha)
    {
        var dia = fecha.Date;

        var pedidos = Repository.Query()
            .Include(x => x.Cliente)
            .Include(x => x.Detalles)
                .ThenInclude(d => d.Producto)
            .Where(x => x.FechaEntrega == dia && x.Estado == EstadoPedido.Pendiente)
            .OrderBy(x => x.Id)
            .ToList();

        var resumen = pedidos
            .SelectMany(p => p.Detalles)
            .GroupBy(d => new { d.ProductoId, d.Producto.Nombre })
            .Select(g => new ProductoCantidadDTO
            {
                ProductoId = g.Key.ProductoId,
                Producto = g.Key.Nombre,
                TotalPiezas = g.Sum(d => d.Cantidad)
            })
            .OrderBy(r => r.Producto)
            .ToList();

        var dto = new PedidosPendientesDTO
        {
            Fecha = dia,
            Pedidos = pedidos.Select(p => p.ToDTO()).ToList(),
            ResumenProductos = resumen
        };
        return dto;
    }

    //reporte de productos mas pedidos pero no contando los canelados
    public List<ProductoCantidadDTO> ProductosMasPedidos(int top)
    {
        var lista = DetallesRepository.Query()
            .Where(d => d.Pedido.Estado != EstadoPedido.Cancelado)
            .GroupBy(d => new { d.ProductoId, d.Producto.Nombre })
            .Select(g => new ProductoCantidadDTO
            {
                ProductoId = g.Key.ProductoId,
                Producto = g.Key.Nombre,
                TotalPiezas = g.Sum(d => d.Cantidad)
            })
            .OrderByDescending(r => r.TotalPiezas)
            .Take(top)
            .ToList();
        return lista;
    }

    // cuanto se vendió en el mes p0r fecha entrega sin los cancelados
    public VentasMesDTO VentasDelMes(int anio, int mes)
    {
        var query = Repository.Query()
            .Where(x => x.Estado != EstadoPedido.Cancelado
                        && x.FechaEntrega.Year == anio
                        && x.FechaEntrega.Month == mes);

        var total = query.Sum(x => (decimal?)x.Total) ?? 0m;
        var pagado = query.Where(x => x.Pagado).Sum(x => (decimal?)x.Total) ?? 0m;
        var cantidad = query.Count();

        var dto = new VentasMesDTO
        {
            Anio = anio,
            Mes = mes,
            NumeroPedidos = cantidad,
            TotalVentas = total,
            TotalPagado = pagado,
            TotalPorCobrar = total - pagado
        };
        return dto;
    }
}
