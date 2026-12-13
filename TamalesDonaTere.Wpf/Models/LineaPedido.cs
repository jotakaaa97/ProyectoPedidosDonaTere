using TamalesDonaTere.Wpf.Infrastructure;

namespace TamalesDonaTere.Wpf.Models;


public class LineaPedido : ObservableObject
{
    private int _cantidad;

    public int ProductoId { get; set; }
    public string Producto { get; set; } = string.Empty;
    public decimal PrecioUnitario { get; set; }

    public int Cantidad
    {
        get => _cantidad;
        set
        {
            if (SetProperty(ref _cantidad, value))
            {
                OnPropertyChanged(nameof(Subtotal));
                OnPropertyChanged(nameof(SubtotalTexto));
            }
        }
    }

    public decimal Subtotal => Cantidad * PrecioUnitario;
    public string SubtotalTexto => Formato.Dinero(Subtotal);
    public string PrecioTexto => Formato.Dinero(PrecioUnitario);
}
