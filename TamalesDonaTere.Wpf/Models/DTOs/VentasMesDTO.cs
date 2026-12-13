namespace TamalesDonaTere.Wpf.Models.DTOs;

public class VentasMesDTO
{
    public int Anio { get; set; }
    public int Mes { get; set; }
    public int NumeroPedidos { get; set; }
    public decimal TotalVentas { get; set; }
    public decimal TotalPagado { get; set; }
    public decimal TotalPorCobrar { get; set; }
}
