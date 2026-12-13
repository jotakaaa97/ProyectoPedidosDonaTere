namespace TamalesDonaTere.Wpf.Models;

public class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int CategoriaId { get; set; }
    public string CategoriaNombre { get; set; } = string.Empty;
    public bool Disponible { get; set; }

    public string PrecioTexto => Formato.Dinero(Precio);
    public string TextoDisponibilidad => Disponible ? "Disponible hoy" : "No hay hoy";
}
