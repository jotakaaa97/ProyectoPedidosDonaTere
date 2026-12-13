namespace TamalesDonaTere.Wpf.ViewModels;

public class Seccion
{
    public Seccion(string icono, string titulo, object viewModel)
    {
        Icono = icono;
        Titulo = titulo;
        ViewModel = viewModel;
    }

    public string Icono { get; }
    public string Titulo { get; }
    public object ViewModel { get; }
}
