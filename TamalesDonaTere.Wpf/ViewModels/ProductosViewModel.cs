using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using TamalesDonaTere.Wpf.Infrastructure;
using TamalesDonaTere.Wpf.Models;
using TamalesDonaTere.Wpf.Services;

namespace TamalesDonaTere.Wpf.ViewModels;

public class ProductosViewModel : ViewModelBase
{
    private readonly ProductosService _service;
    private string _nombre = string.Empty;
    private string _precioTexto = string.Empty;
    private Categoria? _categoriaSeleccionada;
    private bool _disponible = true;
    private string _nuevaCategoria = string.Empty;
    private int _editandoId;
    private bool _mostrandoFormulario;

    public ObservableCollection<GrupoProductos> Grupos { get; } = new();
    public ObservableCollection<Categoria> Categorias { get; } = new();

    public string Nombre
    {
        get => _nombre;
        set => SetProperty(ref _nombre, value);
    }

    public string PrecioTexto
    {
        get => _precioTexto;
        set => SetProperty(ref _precioTexto, value);
    }

    public Categoria? CategoriaSeleccionada
    {
        get => _categoriaSeleccionada;
        set => SetProperty(ref _categoriaSeleccionada, value);
    }

    public bool Disponible
    {
        get => _disponible;
        set => SetProperty(ref _disponible, value);
    }

    public string NuevaCategoria
    {
        get => _nuevaCategoria;
        set => SetProperty(ref _nuevaCategoria, value);
    }

    public bool MostrandoFormulario
    {
        get => _mostrandoFormulario;
        private set => SetProperty(ref _mostrandoFormulario, value);
    }

    public string TituloFormulario => _editandoId == 0 ? "Nuevo producto" : "Editar producto";
    public bool SinProductos => Grupos.Count == 0;

    public ICommand NuevoCommand { get; }
    public ICommand EditarCommand { get; }
    public ICommand GuardarCommand { get; }
    public ICommand CancelarCommand { get; }
    public ICommand EliminarCommand { get; }
    public ICommand AlternarDisponibilidadCommand { get; }
    public ICommand CrearCategoriaCommand { get; }

    public event Action? DatosCambiaron;

    public ProductosViewModel(ProductosService service)
    {
        _service = service;

        Grupos.CollectionChanged += (_, _) => OnPropertyChanged(nameof(SinProductos));

        NuevoCommand = new RelayCommand(Nuevo);
        EditarCommand = new RelayCommand<Producto>(Editar);
        GuardarCommand = new AsyncRelayCommand(GuardarAsync);
        CancelarCommand = new RelayCommand(Cancelar);
        EliminarCommand = new AsyncRelayCommand<Producto>(EliminarAsync);
        AlternarDisponibilidadCommand = new AsyncRelayCommand<Producto>(AlternarAsync);
        CrearCategoriaCommand = new AsyncRelayCommand(CrearCategoriaAsync);
    }

    public Task CargarAsync() => Ejecutar(Recargar);

    private async Task Recargar()
    {
        var categorias = await _service.GetCategorias();
        Categorias.Clear();
        foreach (var c in categorias) Categorias.Add(c);

        var productos = await _service.GetAll();
        Grupos.Clear();
        foreach (var grupo in productos.GroupBy(p => p.CategoriaNombre))
            Grupos.Add(new GrupoProductos(grupo.Key, grupo));
    }

    private void Nuevo()
    {
        LimpiarFormulario();
        LimpiarMensaje();
        MostrandoFormulario = true;
    }

    private void Editar(Producto producto)
    {
        _editandoId = producto.Id;
        Nombre = producto.Nombre;
        PrecioTexto = producto.Precio.ToString("0.##", CultureInfo.InvariantCulture);
        CategoriaSeleccionada = Categorias.FirstOrDefault(c => c.Id == producto.CategoriaId);
        Disponible = producto.Disponible;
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
        PrecioTexto = string.Empty;
        CategoriaSeleccionada = null;
        Disponible = true;
        OnPropertyChanged(nameof(TituloFormulario));
    }

    private Task GuardarAsync() => Ejecutar(async () =>
    {
        if (!decimal.TryParse(PrecioTexto, NumberStyles.Number, CultureInfo.InvariantCulture, out var precio))
        {
            Error("El precio debe ser un número, por ejemplo 25 o 25.50.");
            return;
        }

        var categoriaId = CategoriaSeleccionada?.Id ?? 0;

        if (_editandoId == 0)
        {
            var creado = await _service.Create(Nombre, precio, categoriaId, Disponible);
            Info($"Listo, se agregó {creado.Nombre}.");
        }
        else
        {
            var editado = await _service.Update(_editandoId, Nombre, precio, categoriaId);

            if (editado.Disponible != Disponible)
                await _service.CambiarDisponibilidad(_editandoId, Disponible);

            Info($"Se actualizó {editado.Nombre}.");
        }

        await Recargar();
        LimpiarFormulario();
        MostrandoFormulario = false;
        DatosCambiaron?.Invoke();
    });


    private Task AlternarAsync(Producto producto) => Ejecutar(async () =>
    {
        var nuevoValor = !producto.Disponible;
        await _service.CambiarDisponibilidad(producto.Id, nuevoValor);
        Info(nuevoValor
            ? $"{producto.Nombre}: ya hay hoy."
            : $"{producto.Nombre}: marcado como que no hay hoy.");

        await Recargar();
        DatosCambiaron?.Invoke();
    });

    private Task EliminarAsync(Producto producto) => Ejecutar(async () =>
    {
        if (!await Confirmar($"¿Quitar {producto.Nombre} de tus productos?\nLos pedidos anteriores se conservan."))
            return;

        await _service.Delete(producto.Id);
        Info($"{producto.Nombre} ya no aparece en tus productos.");

        await Recargar();
        if (_editandoId == producto.Id) LimpiarFormulario();
        DatosCambiaron?.Invoke();
    });

    private Task CrearCategoriaAsync() => Ejecutar(async () =>
    {
        var creada = await _service.CrearCategoria(NuevaCategoria);
        NuevaCategoria = string.Empty;
        Info($"Categoría \"{creada.Nombre}\" creada.");

        await Recargar();
        CategoriaSeleccionada = Categorias.FirstOrDefault(c => c.Id == creada.Id);
    });
}
