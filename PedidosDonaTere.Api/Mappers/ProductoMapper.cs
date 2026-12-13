using PedidosDonaTere.Api.Entities;
using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Api.Mappers;

public static class ProductoMapper
{
    public static ProductoDTO ToDTO(this Productos producto)
    {
        var dto = new ProductoDTO
        {
            Id = producto.Id,
            Nombre = producto.Nombre,
            Precio = producto.Precio,
            CategoriaId = producto.CategoriaId,
            CategoriaNombre = producto.Categoria?.Nombre ?? string.Empty,
            Disponible = producto.Disponible
        };
        return dto;
    }

    public static Productos ToEntity(this CreateProductoDTO dto)
    {
        var producto = new Productos
        {
            Nombre = dto.Nombre.Trim(),
            Precio = dto.Precio,
            CategoriaId = dto.CategoriaId,
            Disponible = dto.Disponible,
            Activo = true
        };
        return producto;
    }

    public static void ApplyTo(this EditProductoDTO dto, Productos producto)
    {
        producto.Nombre = dto.Nombre.Trim();
        producto.Precio = dto.Precio;
        producto.CategoriaId = dto.CategoriaId;
    }
}
