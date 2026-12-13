using System.Windows;
using TamalesDonaTere.Wpf.Infrastructure;
using TamalesDonaTere.Wpf.Services;
using TamalesDonaTere.Wpf.ViewModels;

namespace TamalesDonaTere.Wpf;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // Se arma todo aquí: ApiClient → servicios → ViewModels → ViewModel principal
        var api = new ApiClient(ApiConfig.BaseUrl);
        var clientes = new ClientesService(api);
        var productos = new ProductosService(api);
        var pedidos = new PedidosService(api);
        var reportes = new ReportesService(api);

        var viewModel = new MainViewModel(
            new PedidosViewModel(pedidos),
            new NuevoPedidoViewModel(clientes, productos, pedidos),
            new ProductosViewModel(productos),
            new ClientesViewModel(clientes),
            new ReportesViewModel(reportes));

        // El cuadro de confirmación vive en la ventana (vista), no en los ViewModels.
        viewModel.ConfigurarConfirmacion(mensaje => Task.FromResult(
            MessageBox.Show(mensaje, "Doña Tere", MessageBoxButton.YesNo, MessageBoxImage.Question)
                == MessageBoxResult.Yes));

        DataContext = viewModel;
        Loaded += async (_, _) => await viewModel.InicializarAsync();
    }
}
