using System.Collections.ObjectModel;
using System.Windows.Input;
using TamalesDonaTere.Wpf.Infrastructure;
using TamalesDonaTere.Wpf.Models;
using TamalesDonaTere.Wpf.Services;

namespace TamalesDonaTere.Wpf.ViewModels;

public class NuevoPedidoViewModel : ViewModelBase
{
    private readonly ClientesService _clientes;
    private readonly ProductosService _productos;
    private readonly PedidosService _pedidos;
    private Cliente? _clienteSeleccionado;
    private DateTime _fechaEntrega = DateTime.Today.AddDays(1);
    private bool _pagado;

    public ObservableCollection<Cliente> Clientes { get; } = new();


    public ObservableCollection<GrupoProductos> Grupos { get; } = new();

    public ObservableCollection<LineaPedido> Lineas { get; } = new();

    public Cliente? ClienteSeleccionado
    {
        get => _clienteSeleccionado;
        set => SetProperty(ref _clienteSeleccionado, value);
    }

    public DateTime FechaEntrega
    {
        get => _fechaEntrega;
        set => SetProperty(ref _fechaEntrega, value);
    }

    public bool Pagado
    {
        get => _pagado;
        set => SetProperty(ref _pagado, value);
    }

    
    public DateTime FechaMinima => DateTime.Today.AddDays(1);

    public decimal Total => Lineas.Sum(l => l.Subtotal);
    public string TotalTexto => Formato.Dinero(Total);
    public int Piezas => Lineas.Sum(l => l.Cantidad);
    public bool SinLineas => Lineas.Count == 0;
    public bool HayLineas => Lineas.Count > 0;

    public ICommand AgregarProductoCommand { get; }
    public ICommand MasCommand { get; }
    public ICommand MenosCommand { get; }
    public ICommand QuitarCommand { get; }
    public ICommand GuardarCommand { get; }
    public ICommand LimpiarCommand { get; }

    public event Action? PedidoGuardado;

    public NuevoPedidoViewModel(ClientesService clientes, ProductosService productos, PedidosService pedidos)
    {
        _clientes = clientes;
        _productos = productos;
        _pedidos = pedidos;

        AgregarProductoCommand = new RelayCommand<Producto>(Agregar);
        MasCommand = new RelayCommand<LineaPedido>(Mas);
        MenosCommand = new RelayCommand<LineaPedido>(Menos);
        QuitarCommand = new RelayCommand<LineaPedido>(Quitar);
        GuardarCommand = new AsyncRelayCommand(GuardarAsync);
        LimpiarCommand = new RelayCommand(LimpiarTodo);
    }

    public Task CargarAsync() => Ejecutar(async () =>
    {
        var clientes = await _clientes.GetAll();
        var seleccionado = ClienteSeleccionado?.Id;
        Clientes.Clear();
        foreach (var c in clientes) Clientes.Add(c);
        ClienteSeleccionado = Clientes.FirstOrDefault(c => c.Id == seleccionado);

        var productos = await _productos.GetAll(soloDisponibles: true);
        Grupos.Clear();
        foreach (var grupo in productos.GroupBy(p => p.CategoriaNombre))
            Grupos.Add(new GrupoProductos(grupo.Key, grupo));
    });


    private void Agregar(Producto producto)
    {
        var existente = Lineas.FirstOrDefault(l => l.ProductoId == producto.Id);
        if (existente != null)
        {
            existente.Cantidad++;
        }
        else
        {
            Lineas.Add(new LineaPedido
            {
                ProductoId = producto.Id,
                Producto = producto.Nombre,
                PrecioUnitario = producto.Precio,
                Cantidad = 1
            });
        }

        LimpiarMensaje();
        RefrescarTotales();
    }

    private void Mas(LineaPedido linea)
    {
        linea.Cantidad++;
        RefrescarTotales();
    }

    private void Menos(LineaPedido linea)
    {
        if (linea.Cantidad > 1)
            linea.Cantidad--;
        else
            Lineas.Remove(linea);

        RefrescarTotales();
    }

    private void Quitar(LineaPedido linea)
    {
        Lineas.Remove(linea);
        RefrescarTotales();
    }

    private void LimpiarTodo()
    {
        Lineas.Clear();
        ClienteSeleccionado = null;
        FechaEntrega = FechaMinima;
        Pagado = false;
        LimpiarMensaje();
        RefrescarTotales();
    }

    private void RefrescarTotales()
    {
        OnPropertyChanged(nameof(Total));
        OnPropertyChanged(nameof(TotalTexto));
        OnPropertyChanged(nameof(Piezas));
        OnPropertyChanged(nameof(SinLineas));
        OnPropertyChanged(nameof(HayLineas));
    }

    private Task GuardarAsync() => Ejecutar(async () =>
    {
        if (ClienteSeleccionado == null)
        {
            Error("Elige para qué cliente es el pedido.");
            return;
        }

        if (FechaEntrega.Date <= DateTime.Today)
        {
            Error("La fecha de entrega debe ser a partir de mañana.");
            return;
        }

        if (Lineas.Count == 0)
        {
            Error("Toca los productos para agregarlos al pedido.");
            return;
        }

        var pedido = await _pedidos.Create(ClienteSeleccionado.Id, FechaEntrega, Pagado, Lineas);

        var mensaje = $"Pedido #{pedido.Id} guardado para el {pedido.FechaTexto}. Total: {pedido.TotalTexto}.";
        LimpiarTodo();
        Info(mensaje);
        PedidoGuardado?.Invoke();
    });
}
