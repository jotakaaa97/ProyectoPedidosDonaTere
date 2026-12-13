namespace TamalesDonaTere.Wpf.Models.DTOs;

public class CreatePedidoDTO
{
    public int ClienteId { get; set; }
    public DateTime FechaEntrega { get; set; }
    public bool Pagado { get; set; }
    public List<CreateDetalleDTO> Detalles { get; set; } = new();
}
