namespace TamalesDonaTere.Wpf.Models.DTOs;

public class PedidoDTO
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public string ClienteNombre { get; set; } = string.Empty;
    public string ClienteTelefono { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
    public DateTime FechaEntrega { get; set; }
    public bool Pagado { get; set; }
    public string Estado { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public List<DetallePedidoDTO> Detalles { get; set; } = new();
}
