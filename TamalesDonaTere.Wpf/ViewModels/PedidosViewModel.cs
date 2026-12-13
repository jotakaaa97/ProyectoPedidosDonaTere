using System.Collections.ObjectModel;
using System.Windows.Input;
using TamalesDonaTere.Wpf.Infrastructure;
using TamalesDonaTere.Wpf.Models;
using TamalesDonaTere.Wpf.Services;

namespace TamalesDonaTere.Wpf.ViewModels;

public class PedidosViewModel : ViewModelBase
{
    private readonly PedidosService _service;
    private Pedido? _seleccionado;
    private string _filtroEstado = "Pendientes";
    private bool _soloDeben;
    private bool _usarFecha;
    private DateTime _fechaFiltro = DateTime.Today;

    public ObservableCollection<Pedido> Pedidos { get; } = new();

    public ObservableCollection<string> Estados { get; } = new()
    {
        "Pendientes", "Entregados", "Cancelados", "Todos"
    };

    public Pedido? Seleccionado
    {
        get => _seleccionado;
        set
        {
            if (SetProperty(ref _seleccionado, value))
                RefrescarSeleccion();
        }
    }

    public string FiltroEstado
    {
        get => _filtroEstado;
        set => SetProperty(ref _filtroEstado, value);
    }


    public bool SoloDeben
    {
        get => _soloDeben;
        set => SetProperty(ref _soloDeben, value);
    }

    public bool UsarFecha
    {
        get => _usarFecha;
        set => SetProperty(ref _usarFecha, value);
    }

    public DateTime FechaFiltro
    {
        get => _fechaFiltro;
        set => SetProperty(ref _fechaFiltro, value);
    }

    public bool SinPedidos => Pedidos.Count == 0;
    public bool HayPedidoSeleccionado => Seleccionado != null;
    public bool SinSeleccion => Seleccionado == null;
    public bool PuedeCambiarPago => Seleccionado != null && Seleccionado.Estado != EstadoPedido.Cancelado;
    public bool PuedeEntregar => Seleccionado != null && Seleccionado.Estado == EstadoPedido.Pendiente;


    public bool PuedeCancelar => PuedeEntregar && Seleccionado!.FechaEntrega.Date > DateTime.Today;

    public string TextoBotonPago => Seleccionado?.Pagado == true ? "Marcar que debe" : "Marcar como pagado";

    public string AvisoCancelacion =>
        PuedeEntregar && !PuedeCancelar
            ? "Ya no se puede cancelar: es el día de la entrega y los ingredientes ya se compraron."
            : string.Empty;

    public bool HayAvisoCancelacion => AvisoCancelacion.Length > 0;

    public ICommand BuscarCommand { get; }
    public ICommand CambiarPagoCommand { get; }
    public ICommand EntregarCommand { get; }
    public ICommand CancelarPedidoCommand { get; }

    public event Action? DatosCambiaron;

    public PedidosViewModel(PedidosService service)
    {
        _service = service;

        Pedidos.CollectionChanged += (_, _) => OnPropertyChanged(nameof(SinPedidos));

        BuscarCommand = new AsyncRelayCommand(CargarAsync);
        CambiarPagoCommand = new AsyncRelayCommand(CambiarPagoAsync);
        EntregarCommand = new AsyncRelayCommand(EntregarAsync);
        CancelarPedidoCommand = new AsyncRelayCommand(CancelarAsync);
    }

    public Task CargarAsync() => Ejecutar(Recargar);

    private async Task Recargar()
    {
        string? estado = FiltroEstado switch
        {
            "Pendientes" => EstadoPedido.Pendiente,
            "Entregados" => EstadoPedido.Entregado,
            "Cancelados" => EstadoPedido.Cancelado,
            _ => null
        };

        bool? pagado = SoloDeben ? false : null;
        DateTime? fecha = UsarFecha ? FechaFiltro.Date : null;

        var idSeleccionado = Seleccionado?.Id;
        var lista = await _service.GetAll(fecha, estado, pagado);

        Pedidos.Clear();
        foreach (var p in lista) Pedidos.Add(p);

        // Después de una acción se conserva el pedido que estaba abierto.
        Seleccionado = Pedidos.FirstOrDefault(p => p.Id == idSeleccionado);
    }

    private void RefrescarSeleccion()
    {
        OnPropertyChanged(nameof(HayPedidoSeleccionado));
        OnPropertyChanged(nameof(SinSeleccion));
        OnPropertyChanged(nameof(PuedeCambiarPago));
        OnPropertyChanged(nameof(PuedeEntregar));
        OnPropertyChanged(nameof(PuedeCancelar));
        OnPropertyChanged(nameof(TextoBotonPago));
        OnPropertyChanged(nameof(AvisoCancelacion));
        OnPropertyChanged(nameof(HayAvisoCancelacion));
    }

    private Task CambiarPagoAsync() => Ejecutar(async () =>
    {
        if (Seleccionado == null) return;

        var id = Seleccionado.Id;
        var nuevoValor = !Seleccionado.Pagado;
        await _service.CambiarPago(id, nuevoValor);
        Info(nuevoValor ? $"Pedido #{id} marcado como pagado." : $"Pedido #{id} marcado como pendiente de pago.");

        await Recargar();
        DatosCambiaron?.Invoke();
    });

    private Task EntregarAsync() => Ejecutar(async () =>
    {
        if (Seleccionado == null) return;

        var id = Seleccionado.Id;
        await _service.CambiarEstado(id, EstadoPedido.Entregado);
        Info($"Pedido #{id} marcado como entregado.");

        await Recargar();
        DatosCambiaron?.Invoke();
    });

    private Task CancelarAsync() => Ejecutar(async () =>
    {
        if (Seleccionado == null) return;
        if (!await Confirmar($"¿Cancelar el pedido #{Seleccionado.Id} de {Seleccionado.ClienteNombre}?")) return;

        var id = Seleccionado.Id;
        await _service.CambiarEstado(id, EstadoPedido.Cancelado);
        Info($"Pedido #{id} cancelado.");

        await Recargar();
        DatosCambiaron?.Invoke();
    });
}
