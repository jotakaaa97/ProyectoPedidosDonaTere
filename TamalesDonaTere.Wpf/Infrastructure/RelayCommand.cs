using System.Windows.Input;

namespace TamalesDonaTere.Wpf.Infrastructure;

/// <summary>Comando sin parámetro (acciones que no tocan la API).</summary>
public class RelayCommand : ICommand
{
    private readonly Action _execute;

    public RelayCommand(Action execute)
    {
        _execute = execute;
    }

    public event EventHandler? CanExecuteChanged { add { } remove { } }

    public bool CanExecute(object? parameter) => true;

    public void Execute(object? parameter) => _execute();
}

public class RelayCommand<T> : ICommand
{
    private readonly Action<T> _execute;

    public RelayCommand(Action<T> execute)
    {
        _execute = execute;
    }

    public event EventHandler? CanExecuteChanged { add { } remove { } }

    public bool CanExecute(object? parameter) => true;

    public void Execute(object? parameter)
    {
        if (parameter is T valor)
            _execute(valor);
    }
}

/// <summary>Comando async (llamadas a la API). Evita el doble clic mientras se ejecuta.</summary>
public class AsyncRelayCommand : ICommand
{
    private readonly Func<Task> _execute;
    private bool _ejecutando;

    public AsyncRelayCommand(Func<Task> execute)
    {
        _execute = execute;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => !_ejecutando;

    public async void Execute(object? parameter)
    {
        if (_ejecutando) return;

        Cambiar(true);
        try
        {
            // Los ViewModels capturan los errores dentro de Ejecutar(...)
            await _execute();
        }
        finally
        {
            Cambiar(false);
        }
    }

    private void Cambiar(bool ejecutando)
    {
        _ejecutando = ejecutando;
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}

public class AsyncRelayCommand<T> : ICommand
{
    private readonly Func<T, Task> _execute;
    private bool _ejecutando;

    public AsyncRelayCommand(Func<T, Task> execute)
    {
        _execute = execute;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => !_ejecutando;

    public async void Execute(object? parameter)
    {
        if (_ejecutando || parameter is not T valor) return;

        Cambiar(true);
        try
        {
            await _execute(valor);
        }
        finally
        {
            Cambiar(false);
        }
    }

    private void Cambiar(bool ejecutando)
    {
        _ejecutando = ejecutando;
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
