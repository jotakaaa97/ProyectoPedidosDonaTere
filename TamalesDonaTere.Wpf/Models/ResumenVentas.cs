namespace TamalesDonaTere.Wpf.Models;

public class ResumenVentas
{
    public int Anio { get; set; }
    public int Mes { get; set; }
    public int NumeroPedidos { get; set; }
    public decimal TotalVentas { get; set; }
    public decimal TotalPagado { get; set; }
    public decimal TotalPorCobrar { get; set; }

    public string VendidoTexto => Formato.Dinero(TotalVentas);
    public string CobradoTexto => Formato.Dinero(TotalPagado);
    public string PorCobrarTexto => Formato.Dinero(TotalPorCobrar);
}
