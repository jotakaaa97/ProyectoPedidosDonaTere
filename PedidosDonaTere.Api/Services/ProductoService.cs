using Microsoft.EntityFrameworkCore;
using PedidosDonaTere.Api.Entities;
using PedidosDonaTere.Api.Mappers;
using PedidosDonaTere.Api.Repositories;
using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Api.Services;

public class ProductoService
{
    public Repository<Productos> Repository;

    public ProductoService(Repository<Productos> repository)
    {
        Repository = repository;
    }

    public List<ProductoDTO> GetAll(int? categoriaId, bool? disponible)
    {
        var query = Repository.Query().Include(x => x.Categoria).Where(x => x.Activo);

        if (categoriaId.HasValue)
        {
            query = query.Where(x => x.CategoriaId == categoriaId.Value);
        }

        if (disponible.HasValue)
        {
            query = query.Where(x => x.Disponible == disponible.Value);
        }

        var todos = query.OrderBy(x => x.Categoria.Nombre).ThenBy(x => x.Nombre).ToList()
            .Select(x => x.ToDTO()).ToList();
        return todos;
    }

    public ProductoDTO? GetById(int id)
    {
        var data = Repository.Query()
            .Include(x => x.Categoria)
            .FirstOrDefault(x => x.Id == id && x.Activo);

        if (data == null) return null;
        return data.ToDTO();
    }

    public ProductoDTO? Create(CreateProductoDTO dto)
    {
        var data = Repository.Add(dto.ToEntity());
        return GetById(data.Id);
    }

    public ProductoDTO? Update(EditProductoDTO dto)
    {
        var data = Repository.GetById(dto.Id);
        if (data != null && data.Activo)
        {
            dto.ApplyTo(data);
            Repository.Update(data);
            return GetById(data.Id);
        }
        return null;
    }

    // Activa o desactiva el producto del dia sin eliminarlo
    public ProductoDTO? CambiarDisponibilidad(CambiarDisponibilidadDTO dto)
    {
        var data = Repository.GetById(dto.Id);
        if (data != null && data.Activo)
        {
            data.Disponible = dto.Disponible;
            Repository.Update(data);
            return GetById(data.Id);
        }
        return null;
    }

    // Baja logica ya q el producto sigue existiendo en los pedidos anteriores
    public bool Delete(int id)
    {
        var data = Repository.GetById(id);
        if (data != null && data.Activo)
        {
            data.Activo = false;
            Repository.Update(data);
            return true;
        }

        return false;
    }
}
