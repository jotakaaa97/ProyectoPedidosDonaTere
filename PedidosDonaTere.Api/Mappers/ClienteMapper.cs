using PedidosDonaTere.Api.Entities;
using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Api.Mappers;

public static class ClienteMapper
{
    public static ClienteDTO ToDTO(this Clientes cliente)
    {
        var dto = new ClienteDTO
        {
            Id = cliente.Id,
            Nombre = cliente.Nombre,
            Telefono = cliente.Telefono
        };
        return dto;
    }

    public static Clientes ToEntity(this CreateClienteDTO dto)
    {
        var cliente = new Clientes
        {
            Nombre = dto.Nombre.Trim(),
            Telefono = dto.Telefono.Trim(),
            Activo = true
        };
        return cliente;
    }

    public static void ApplyTo(this EditClienteDTO dto, Clientes cliente)
    {
        cliente.Nombre = dto.Nombre.Trim();
        cliente.Telefono = dto.Telefono.Trim();
    }
}
