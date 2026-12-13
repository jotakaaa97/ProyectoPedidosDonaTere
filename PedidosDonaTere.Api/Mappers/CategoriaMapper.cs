using PedidosDonaTere.Api.Entities;
using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Api.Mappers;

public static class CategoriaMapper
{
    public static CategoriaDTO ToDTO(this Categorias categoria)
    {
        var dto = new CategoriaDTO
        {
            Id = categoria.Id,
            Nombre = categoria.Nombre,
        };
        return dto;
    }

    public static CategoriaConProductosDTO ToDTOConProductos(this Categorias categoria)
    {
        var dto = new CategoriaConProductosDTO
        {
            Id = categoria.Id,
            Nombre = categoria.Nombre,
            Productos = categoria.Productos.Where(p => p.Activo).Select(p => p.ToDTO()).ToList()
        };
        return dto;
    }

    public static Categorias ToEntity(this CreateCategoriaDTO dto)
    {
        var categoria = new Categorias
        {
            Nombre = dto.Nombre.Trim(),
            Activo = true
        };
        return categoria;
    }

    public static void ApplyTo(this EditCategoriaDTO dto, Categorias categoria)
    {
        categoria.Nombre = dto.Nombre.Trim();
    }
}
