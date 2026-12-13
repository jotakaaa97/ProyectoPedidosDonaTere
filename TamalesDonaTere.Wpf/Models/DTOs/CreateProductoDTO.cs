namespace TamalesDonaTere.Wpf.Models.DTOs;

public class CreateProductoDTO
{
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int CategoriaId { get; set; }
    public bool Disponible { get; set; } = true;
}
