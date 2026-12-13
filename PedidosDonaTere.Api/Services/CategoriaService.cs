using Microsoft.EntityFrameworkCore;
using PedidosDonaTere.Api.Entities;
using PedidosDonaTere.Api.Mappers;
using PedidosDonaTere.Api.Repositories;
using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Api.Services;

public class CategoriaService
{
    public Repository<Categorias> Repository;

    public CategoriaService(Repository<Categorias> repository)
    {
        Repository = repository;
    }

    public List<CategoriaDTO> GetAll()
    {
        var todas = Repository.GetAll().Where(x => x.Activo).OrderBy(x => x.Nombre).Select(x => x.ToDTO()).ToList();
        return todas;
    }

    public CategoriaConProductosDTO? GetById(int id)
    {
        var categoria = Repository.Query()
            .Include(x => x.Productos)
            .FirstOrDefault(x => x.Id == id && x.Activo);

        if (categoria == null) return null;
        return categoria.ToDTOConProductos();
    }

    public CategoriaDTO? Create(CreateCategoriaDTO dto)
    {
        var data = Repository.Add(dto.ToEntity());
        return data.ToDTO();
    }

    public CategoriaDTO? Update(EditCategoriaDTO dto)
    {
        var data = Repository.GetById(dto.Id);
        if (data != null && data.Activo)
        {
            dto.ApplyTo(data);
            Repository.Update(data);
            return data.ToDTO();
        }
        return null;
    }

    // Baja logica pq el acta pide que nada se borre del historial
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
