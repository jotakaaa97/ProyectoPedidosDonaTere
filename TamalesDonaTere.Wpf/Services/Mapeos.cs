using TamalesDonaTere.Wpf.Models;
using TamalesDonaTere.Wpf.Models.DTOs;

namespace TamalesDonaTere.Wpf.Services;

/// <summary>Convierte los DTOs que manda la API en los modelos que usan los ViewModels.</summary>
internal static class Mapeos
{
    public static Categoria ToModel(this CategoriaDTO dto) => new()
    {
        Id = dto.Id,
        Nombre = dto.Nombre
    };

    public static Cliente ToModel(this ClienteDTO dto) => new()
    {
        Id = dto.Id,
        Nombre = dto.Nombre,
        Telefono = dto.Telefono
    };

    public static Producto ToModel(this ProductoDTO dto) => new()
    {
        Id = dto.Id,
        Nombre = dto.Nombre,
        Precio = dto.Precio,
        CategoriaId = dto.CategoriaId,
        CategoriaNombre = dto.CategoriaNombre,
        Disponible = dto.Disponible
    };

    public static LineaPedido ToModel(this DetallePedidoDTO dto) => new()
    {
        ProductoId = dto.ProductoId,
        Producto = dto.ProductoNombre,
        PrecioUnitario = dto.PrecioUnitario,
        Cantidad = dto.Cantidad
    };

    public static Pedido ToModel(this PedidoDTO dto) => new()
    {
        Id = dto.Id,
        ClienteId = dto.ClienteId,
        ClienteNombre = dto.ClienteNombre,
        ClienteTelefono = dto.ClienteTelefono,
        FechaEntrega = dto.FechaEntrega,
        Pagado = dto.Pagado,
        Estado = dto.Estado,
        Total = dto.Total,
        Detalles = dto.Detalles.Select(d => d.ToModel()).ToList()
    };

    public static ProductoCantidad ToModel(this ProductoCantidadDTO dto) => new()
    {
        ProductoId = dto.ProductoId,
        Producto = dto.Producto,
        TotalPiezas = dto.TotalPiezas
    };

    public static ResumenVentas ToModel(this VentasMesDTO dto) => new()
    {
        Anio = dto.Anio,
        Mes = dto.Mes,
        NumeroPedidos = dto.NumeroPedidos,
        TotalVentas = dto.TotalVentas,
        TotalPagado = dto.TotalPagado,
        TotalPorCobrar = dto.TotalPorCobrar
    };
}
