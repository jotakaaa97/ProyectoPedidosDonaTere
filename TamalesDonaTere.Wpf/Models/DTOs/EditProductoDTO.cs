namespace TamalesDonaTere.Wpf.Models.DTOs;

public class EditProductoDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int CategoriaId { get; set; }
}
