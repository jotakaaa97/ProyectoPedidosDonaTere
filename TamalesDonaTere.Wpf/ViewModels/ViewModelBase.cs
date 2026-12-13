using System.Net.Http;
using TamalesDonaTere.Wpf.Infrastructure;

namespace TamalesDonaTere.Wpf.ViewModels;

public abstract class ViewModelBase : ObservableObject
{
    private string _mensaje = string.Empty;
    private bool _esError;
    private bool _estaOcupado;

    public string Mensaje
    {
        get => _mensaje;
        private set
        {
            if (SetProperty(ref _mensaje, value))
                OnPropertyChanged(nameof(TieneMensaje));
        }
    }

    public bool TieneMensaje => !string.IsNullOrEmpty(_mensaje);

    public bool EsError
    {
        get => _esError;
        private set => SetProperty(ref _esError, value);
    }

   
    public bool EstaOcupado
    {
        get => _estaOcupado;
        private set => SetProperty(ref _estaOcupado, value);
    }

    
    public Func<string, Task<bool>> Confirmar { get; set; } = _ => Task.FromResult(true);

    protected void Info(string mensaje)
    {
        EsError = false;
        Mensaje = mensaje;
    }

    protected void Error(string mensaje)
    {
        EsError = true;
        Mensaje = mensaje;
    }

    protected void LimpiarMensaje()
    {
        EsError = false;
        Mensaje = string.Empty;
    }

   
    protected async Task Ejecutar(Func<Task> accion)
    {
        EstaOcupado = true;
        try
        {
            await accion();
        }
        catch (ApiException ex)
        {
            Error(ex.Message);
        }
        catch (TaskCanceledException)
        {
            Error("La API tardó demasiado en responder.");
        }
        catch (HttpRequestException)
        {
            Error("No se pudo conectar con la API. Revisa que esté encendida.");
        }
        catch (Exception ex)
        {
            Error($"Ocurrió un error inesperado: {ex.Message}");
        }
        finally
        {
            EstaOcupado = false;
        }
    }
}
