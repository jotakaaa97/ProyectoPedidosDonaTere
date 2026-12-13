
namespace PedidosDonaTere.Core.DTOs;

public class CategoriaConProductosDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public List<ProductoDTO> Productos { get; set; } = new();
}
