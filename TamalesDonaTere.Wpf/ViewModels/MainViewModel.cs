using TamalesDonaTere.Wpf.Infrastructure;
using System.Collections.ObjectModel;

namespace TamalesDonaTere.Wpf.ViewModels;

public class MainViewModel : ObservableObject
{
    public PedidosViewModel Pedidos { get; }
    public NuevoPedidoViewModel NuevoPedido { get; }
    public ProductosViewModel Productos { get; }
    public ClientesViewModel Clientes { get; }
    public ReportesViewModel Reportes { get; }

    public ObservableCollection<Seccion> Secciones { get; }

    private Seccion _seccionActual;

    public Seccion SeccionActual
    {
        get => _seccionActual;
        set => SetProperty(ref _seccionActual, value);
    }

    public MainViewModel(
        PedidosViewModel pedidos,
        NuevoPedidoViewModel nuevoPedido,
        ProductosViewModel productos,
        ClientesViewModel clientes,
        ReportesViewModel reportes)
    {
        Pedidos = pedidos;
        NuevoPedido = nuevoPedido;
        Productos = productos;
        Clientes = clientes;
        Reportes = reportes;

        // Cuando algo cambia en una pantalla, las demás se actualizan solas.
        Productos.DatosCambiaron += async () => await NuevoPedido.CargarAsync();
        Clientes.DatosCambiaron += async () => await NuevoPedido.CargarAsync();

        NuevoPedido.PedidoGuardado += async () =>
        {
            await Pedidos.CargarAsync();
            await Reportes.CargarAsync();
        };

        Pedidos.DatosCambiaron += async () => await Reportes.CargarAsync();

        Secciones = new ObservableCollection<Seccion>
        {
            new("🧾", "Pedidos", Pedidos),
            new("➕", "Nuevo pedido", NuevoPedido),
            new("🍽️", "Productos", Productos),
            new("👥", "Clientes", Clientes),
            new("📊", "Reportes", Reportes)
        };
        _seccionActual = Secciones[0];
    }


    public void ConfigurarConfirmacion(Func<string, Task<bool>> confirmar)
    {
        Pedidos.Confirmar = confirmar;
        NuevoPedido.Confirmar = confirmar;
        Productos.Confirmar = confirmar;
        Clientes.Confirmar = confirmar;
        Reportes.Confirmar = confirmar;
    }

    public async Task InicializarAsync()
    {
        await Productos.CargarAsync();
        await Clientes.CargarAsync();
        await NuevoPedido.CargarAsync();
        await Pedidos.CargarAsync();
        await Reportes.CargarAsync();
    }
}
