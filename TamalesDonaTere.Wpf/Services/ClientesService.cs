using TamalesDonaTere.Wpf.Infrastructure;
using TamalesDonaTere.Wpf.Models;
using TamalesDonaTere.Wpf.Models.DTOs;

namespace TamalesDonaTere.Wpf.Services;

public class ClientesService
{
    private readonly ApiClient _api;

    public ClientesService(ApiClient api)
    {
        _api = api;
    }

    public async Task<List<Cliente>> GetAll(string? nombre = null)
    {
        var url = "api/clientes";
        if (!string.IsNullOrWhiteSpace(nombre))
            url += $"?nombre={Uri.EscapeDataString(nombre.Trim())}";

        var lista = await _api.GetAsync<List<ClienteDTO>>(url);
        return lista.Select(c => c.ToModel()).ToList();
    }

    public async Task<Cliente> Create(string nombre, string telefono)
    {
        var dto = await _api.PostAsync<ClienteDTO>("api/clientes",
            new CreateClienteDTO { Nombre = nombre, Telefono = telefono });
        return dto.ToModel();
    }

    public async Task<Cliente> Update(int id, string nombre, string telefono)
    {
        var dto = await _api.PutAsync<ClienteDTO>($"api/clientes/{id}",
            new EditClienteDTO { Id = id, Nombre = nombre, Telefono = telefono });
        return dto.ToModel();
    }

    public Task Delete(int id) => _api.DeleteAsync($"api/clientes/{id}");
}
