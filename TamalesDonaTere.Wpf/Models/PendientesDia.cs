namespace TamalesDonaTere.Wpf.Models;

public class PendientesDia
{
    public DateTime Fecha { get; set; }
    public List<Pedido> Pedidos { get; set; } = new();
    public List<ProductoCantidad> Resumen { get; set; } = new();
}
