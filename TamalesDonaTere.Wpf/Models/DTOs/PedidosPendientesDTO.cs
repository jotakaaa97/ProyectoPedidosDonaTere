namespace TamalesDonaTere.Wpf.Models.DTOs;

public class PedidosPendientesDTO
{
    public DateTime Fecha { get; set; }
    public List<PedidoDTO> Pedidos { get; set; } = new();
    public List<ProductoCantidadDTO> ResumenProductos { get; set; } = new();
}
