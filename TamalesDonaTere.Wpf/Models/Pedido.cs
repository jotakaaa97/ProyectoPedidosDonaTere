namespace TamalesDonaTere.Wpf.Models;

public class Pedido
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public string ClienteNombre { get; set; } = string.Empty;
    public string ClienteTelefono { get; set; } = string.Empty;
    public DateTime FechaEntrega { get; set; }
    public bool Pagado { get; set; }
    public string Estado { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public List<LineaPedido> Detalles { get; set; } = new();

    public string FechaTexto => Formato.FechaCorta(FechaEntrega);
    public string TotalTexto => Formato.Dinero(Total);
    public string PagoTexto => Pagado ? "Pagado" : "Debe";
    public int Piezas => Detalles.Sum(d => d.Cantidad);

    public string ResumenProductos => string.Join("\n", Detalles.Select(d => $"{d.Cantidad} × {d.Producto}"));
}
