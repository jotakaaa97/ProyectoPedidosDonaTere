using System.Collections.ObjectModel;
using System.Windows.Input;
using TamalesDonaTere.Wpf.Infrastructure;
using TamalesDonaTere.Wpf.Models;
using TamalesDonaTere.Wpf.Services;

namespace TamalesDonaTere.Wpf.ViewModels;


public class ReportesViewModel : ViewModelBase
{
    private readonly ReportesService _service;
    private DateTime _fechaCocinar = DateTime.Today.AddDays(1);
    private string _tituloCocinar = string.Empty;
    private MesItem? _mesSeleccionado;
    private string _anioTexto = DateTime.Today.Year.ToString();
    private ResumenVentas _ventas = new();

    // Que hay que cocinar
    public ObservableCollection<ProductoCantidad> ResumenCocinar { get; } = new();
    public ObservableCollection<Pedido> PedidosDelDia { get; } = new();

    //  Lo más pedido
    public ObservableCollection<ProductoCantidad> MasPedidos { get; } = new();

    //  Ventas del mes
    public List<MesItem> Meses { get; } = MesItem.Todos();

    public DateTime FechaCocinar
    {
        get => _fechaCocinar;
        set => SetProperty(ref _fechaCocinar, value);
    }

    public string TituloCocinar
    {
        get => _tituloCocinar;
        private set => SetProperty(ref _tituloCocinar, value);
    }

    public MesItem? MesSeleccionado
    {
        get => _mesSeleccionado;
        set => SetProperty(ref _mesSeleccionado, value);
    }

    public string AnioTexto
    {
        get => _anioTexto;
        set => SetProperty(ref _anioTexto, value);
    }

    public ResumenVentas Ventas
    {
        get => _ventas;
        private set => SetProperty(ref _ventas, value);
    }

    public bool NadaQueCocinar => PedidosDelDia.Count == 0;


    public int MaxPiezas => MasPedidos.Count == 0 ? 1 : MasPedidos.Max(r => r.TotalPiezas);

    public ICommand ConsultarCocinarCommand { get; }
    public ICommand ConsultarVentasCommand { get; }
    public ICommand ActualizarMasPedidosCommand { get; }

    public ReportesViewModel(ReportesService service)
    {
        _service = service;
        _mesSeleccionado = Meses.First(m => m.Numero == DateTime.Today.Month);

        ConsultarCocinarCommand = new AsyncRelayCommand(() => Ejecutar(CargarCocinar));
        ConsultarVentasCommand = new AsyncRelayCommand(() => Ejecutar(CargarVentas));
        ActualizarMasPedidosCommand = new AsyncRelayCommand(() => Ejecutar(CargarMasPedidos));
    }

    public Task CargarAsync() => Ejecutar(async () =>
    {
        await CargarCocinar();
        await CargarMasPedidos();
        await CargarVentas();
    });

    private async Task CargarCocinar()
    {
        var dia = await _service.Pendientes(FechaCocinar);

        ResumenCocinar.Clear();
        foreach (var r in dia.Resumen) ResumenCocinar.Add(r);

        PedidosDelDia.Clear();
        foreach (var p in dia.Pedidos) PedidosDelDia.Add(p);

        TituloCocinar = $"Para el {Formato.FechaLarga(dia.Fecha)}";
        OnPropertyChanged(nameof(NadaQueCocinar));
    }

    private async Task CargarMasPedidos()
    {
        var lista = await _service.MasPedidos(10);
        MasPedidos.Clear();
        var maximo = lista.Count == 0 ? 1 : lista.Max(r => r.TotalPiezas);
        foreach (var r in lista)
        {
            r.Proporcion = (double)r.TotalPiezas / maximo;
            MasPedidos.Add(r);
        }
        OnPropertyChanged(nameof(MaxPiezas));
    }

    private async Task CargarVentas()
    {
        if (MesSeleccionado == null || !int.TryParse(AnioTexto, out var anio))
        {
            Error("Elige el mes y escribe el año (por ejemplo 2026).");
            return;
        }

        Ventas = await _service.VentasMes(anio, MesSeleccionado.Numero);
    }
}
