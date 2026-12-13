namespace TamalesDonaTere.Wpf.Models;

public class ProductoCantidad
{
    public int ProductoId { get; set; }
    public string Producto { get; set; } = string.Empty;
    public int TotalPiezas { get; set; }


    public double Proporcion { get; set; }
}
