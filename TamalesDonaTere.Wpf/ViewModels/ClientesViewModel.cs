using System.Collections.ObjectModel;
using System.Windows.Input;
using TamalesDonaTere.Wpf.Infrastructure;
using TamalesDonaTere.Wpf.Models;
using TamalesDonaTere.Wpf.Services;

namespace TamalesDonaTere.Wpf.ViewModels;

public class ClientesViewModel : ViewModelBase
{
    private readonly ClientesService _service;
    private string _busqueda = string.Empty;
    private string _nombre = string.Empty;
    private string _telefono = string.Empty;
    private int _editandoId;
    private bool _mostrandoFormulario;

    public ObservableCollection<Cliente> Clientes { get; } = new();

    public string Busqueda
    {
        get => _busqueda;
        set => SetProperty(ref _busqueda, value);
    }

    public string Nombre
    {
        get => _nombre;
        set => SetProperty(ref _nombre, value);
    }

    public string Telefono
    {
        get => _telefono;
        set => SetProperty(ref _telefono, value);
    }

    /// <summary>En el celular el formulario aparece al tocar "Nuevo" o "Editar"; en la compu siempre está visible.</summary>
    public bool MostrandoFormulario
    {
        get => _mostrandoFormulario;
        private set => SetProperty(ref _mostrandoFormulario, value);
    }

    public string TituloFormulario => _editandoId == 0 ? "Nuevo cliente" : "Editar cliente";
    public bool SinClientes => Clientes.Count == 0;

    public ICommand BuscarCommand { get; }
    public ICommand NuevoCommand { get; }
    public ICommand EditarCommand { get; }
    public ICommand GuardarCommand { get; }
    public ICommand CancelarCommand { get; }
    public ICommand EliminarCommand { get; }

    public event Action? DatosCambiaron;

    public ClientesViewModel(ClientesService service)
    {
        _service = service;

        Clientes.CollectionChanged += (_, _) => OnPropertyChanged(nameof(SinClientes));

        BuscarCommand = new AsyncRelayCommand(CargarAsync);
        NuevoCommand = new RelayCommand(Nuevo);
        EditarCommand = new RelayCommand<Cliente>(Editar);
        GuardarCommand = new AsyncRelayCommand(GuardarAsync);
        CancelarCommand = new RelayCommand(Cancelar);
        EliminarCommand = new AsyncRelayCommand<Cliente>(EliminarAsync);
    }

    public Task CargarAsync() => Ejecutar(Recargar);

    private async Task Recargar()
    {
        var lista = await _service.GetAll(Busqueda);
        Clientes.Clear();
        foreach (var c in lista) Clientes.Add(c);
    }

    private void Nuevo()
    {
        LimpiarFormulario();
        LimpiarMensaje();
        MostrandoFormulario = true;
    }

    private void Editar(Cliente cliente)
    {
        _editandoId = cliente.Id;
        Nombre = cliente.Nombre;
        Telefono = cliente.Telefono;
        OnPropertyChanged(nameof(TituloFormulario));
        LimpiarMensaje();
        MostrandoFormulario = true;
    }

    private void Cancelar()
    {
        LimpiarFormulario();
        LimpiarMensaje();
        MostrandoFormulario = false;
    }

    private void LimpiarFormulario()
    {
        _editandoId = 0;
        Nombre = string.Empty;
        Telefono = string.Empty;
        OnPropertyChanged(nameof(TituloFormulario));
    }

    private Task GuardarAsync() => Ejecutar(async () =>
    {
        if (_editandoId == 0)
        {
            var creado = await _service.Create(Nombre, Telefono);
            Info($"Listo, se registró a {creado.Nombre}.");
        }
        else
        {
            var editado = await _service.Update(_editandoId, Nombre, Telefono);
            Info($"Se actualizaron los datos de {editado.Nombre}.");
        }

        await Recargar();
        LimpiarFormulario();
        MostrandoFormulario = false;
        DatosCambiaron?.Invoke();
    });

    private Task EliminarAsync(Cliente cliente) => Ejecutar(async () =>
    {
        if (!await Confirmar($"¿Quitar a {cliente.Nombre} de tus clientes?\nSus pedidos anteriores se conservan."))
            return;

        await _service.Delete(cliente.Id);
        Info($"{cliente.Nombre} ya no aparece en tus clientes.");

        await Recargar();
        if (_editandoId == cliente.Id) LimpiarFormulario();
        DatosCambiaron?.Invoke();
    });
}
