using PedidosDonaTere.Api.Entities;
using PedidosDonaTere.Api.Mappers;
using PedidosDonaTere.Api.Repositories;
using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Api.Services;

public class ClienteService
{
    public Repository<Clientes> Repository;

    public ClienteService(Repository<Clientes> repository)
    {
        Repository = repository;
    }

    public List<ClienteDTO> GetAll(string? nombre)
    {
        var query = Repository.Query().Where(x => x.Activo);

        if (!string.IsNullOrWhiteSpace(nombre))
        {
            var filtro = nombre.Trim();
            query = query.Where(x => x.Nombre.Contains(filtro));
        }

        var todos = query.OrderBy(x => x.Nombre).ToList().Select(x => x.ToDTO()).ToList();
        return todos;
    }

    public ClienteDTO? GetById(int id)
    {
        var data = Repository.GetById(id);
        if (data == null || !data.Activo) return null;
        return data.ToDTO();
    }

    public ClienteDTO? Create(CreateClienteDTO dto)
    {
        var data = Repository.Add(dto.ToEntity());
        return data.ToDTO();
    }

    public ClienteDTO? Update(EditClienteDTO dto)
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

    // Baja logica  ya q sus pedidos anteriores se conservan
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
