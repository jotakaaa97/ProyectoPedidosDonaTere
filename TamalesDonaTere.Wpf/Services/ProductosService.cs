using TamalesDonaTere.Wpf.Infrastructure;
using TamalesDonaTere.Wpf.Models;
using TamalesDonaTere.Wpf.Models.DTOs;

namespace TamalesDonaTere.Wpf.Services;

/// <summary>Productos y sus categorías (tamales, pastelitos, bebidas...).</summary>
public class ProductosService
{
    private readonly ApiClient _api;

    public ProductosService(ApiClient api)
    {
        _api = api;
    }

    public async Task<List<Producto>> GetAll(bool? soloDisponibles = null)
    {
        var url = "api/productos";
        if (soloDisponibles.HasValue)
            url += $"?disponible={soloDisponibles.Value.ToString().ToLower()}";

        var lista = await _api.GetAsync<List<ProductoDTO>>(url);
        return lista.Select(p => p.ToModel()).ToList();
    }

    public async Task<Producto> Create(string nombre, decimal precio, int categoriaId, bool disponible)
    {
        var dto = await _api.PostAsync<ProductoDTO>("api/productos",
            new CreateProductoDTO { Nombre = nombre, Precio = precio, CategoriaId = categoriaId, Disponible = disponible });
        return dto.ToModel();
    }

    public async Task<Producto> Update(int id, string nombre, decimal precio, int categoriaId)
    {
        var dto = await _api.PutAsync<ProductoDTO>($"api/productos/{id}",
            new EditProductoDTO { Id = id, Nombre = nombre, Precio = precio, CategoriaId = categoriaId });
        return dto.ToModel();
    }

    /// <summary>Activa o desactiva el producto del día sin eliminarlo.</summary>
    public async Task<Producto> CambiarDisponibilidad(int id, bool disponible)
    {
        var dto = await _api.PutAsync<ProductoDTO>($"api/productos/{id}/disponibilidad",
            new CambiarDisponibilidadDTO { Id = id, Disponible = disponible });
        return dto.ToModel();
    }

    public Task Delete(int id) => _api.DeleteAsync($"api/productos/{id}");

    public async Task<List<Categoria>> GetCategorias()
    {
        var lista = await _api.GetAsync<List<CategoriaDTO>>("api/categorias");
        return lista.Select(c => c.ToModel()).ToList();
    }

    public async Task<Categoria> CrearCategoria(string nombre)
    {
        var dto = await _api.PostAsync<CategoriaDTO>("api/categorias", new CreateCategoriaDTO { Nombre = nombre });
        return dto.ToModel();
    }
}
